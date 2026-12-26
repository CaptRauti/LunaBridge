import argparse
from contextlib import closing
import hashlib
from pathlib import Path
import time

import cv2
import numpy as np
import onnxruntime as ort
from ring import Ring, OUTPUT

SHA = '552d8a984054e59b5d773d24b9b12022b22046ceb2bbc4c9aaeaceb36a9ddf24'


class Effects:
    def __init__(self, model, cuda=False):
        data = Path(model).read_bytes()
        if hashlib.sha256(data).hexdigest() != SHA:
            raise ValueError('Expected OpenCV Zoo PPHumanSeg 2023mar')
        providers = ['CPUExecutionProvider']
        if cuda:
            providers.insert(0, 'CUDAExecutionProvider')
        options = ort.SessionOptions()
        options.intra_op_num_threads = 3
        self.session = ort.InferenceSession(data, options, providers=providers)
        print('Provider:', self.session.get_providers()[0], flush=True)
        self.crop = np.array([.5, .5, 1.])

    def mask(self, frame):
        rgb = cv2.dnn.blobFromImage(frame, 1/127.5, (192, 192), (127.5,)*3, swapRB=True)
        scores = self.session.run(None, {self.session.get_inputs()[0].name: rgb})[0]
        return np.asarray(scores)[0, 1]

    def apply(self, frame, blur=False, replacement=None, auto=False):
        h, w = frame.shape[:2]
        mask = self.mask(frame)
        if blur or replacement is not None:
            if blur:
                small = cv2.resize(frame, (max(1, w//8), max(1, h//8)), interpolation=cv2.INTER_AREA)
                bg = cv2.resize(cv2.GaussianBlur(small, (0, 0), 3), (w, h))
            else:
                bg = cv2.resize(np.asarray(replacement), (w, h))
            alpha = cv2.resize(np.clip((mask-.15)/.7, 0, 1), (w, h))
            frame = cv2.blendLinear(frame, bg, alpha, 1-alpha)
        if auto:
            target = np.array([.5, .5, 1.])
            contours, _ = cv2.findContours((mask > .6).astype('uint8'), cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_SIMPLE)
            if contours:
                person = max(contours, key=cv2.contourArea)
                if cv2.contourArea(person) > .015*mask.size:
                    x, y, width, height = cv2.boundingRect(person)
                    target[:] = ((x+width/2)/192, (y+height/2)/192,
                                 np.clip(max(width, height)*1.15/192, .55, 1))
            self.crop += .16*(target-self.crop)
            cx, cy, scale = self.crop
            cw, ch = round(scale*w), round(scale*h)
            left = min(w-cw, max(0, round(cx*w-cw/2)))
            top = min(h-ch, max(0, round(cy*h-ch/2)))
            frame = cv2.resize(frame[top:top+ch, left:left+cw], (w, h))
        return frame


def main():
    p = argparse.ArgumentParser()
    p.add_argument('--model', default='pp.onnx')
    p.add_argument('--source', default=r'Global\LunaBridgeFrames')
    p.add_argument('--cuda', action='store_true')
    p.add_argument('--auto', action='store_true')
    group = p.add_mutually_exclusive_group()
    group.add_argument('--blur', action='store_true')
    group.add_argument('--replace', type=Path)
    a = p.parse_args()
    if not (a.auto or a.blur or a.replace):
        p.error('Choose --auto, --blur or --replace IMAGE')
    bg = cv2.imdecode(np.frombuffer(a.replace.read_bytes(), np.uint8), 1) if a.replace else None
    if a.replace and bg is None:
        p.error('Invalid background image')
    fx = Effects(a.model, a.cuda)
    with closing(Ring(a.source)) as src, closing(Ring(size=src.size)) as dst:
        print(a.source, '->', OUTPUT, src.size, flush=True)
        last = time.monotonic()
        while True:
            item = src.read()
            if item is None:
                if time.monotonic()-last > 5:
                    raise TimeoutError('No new input in 5 s')
                time.sleep(.003)
                continue
            last = time.monotonic()
            frame, stamp, index = item
            dst.write(fx.apply(frame, a.blur, bg, a.auto), stamp, index)


if __name__ == '__main__':
    try:
        main()
    except KeyboardInterrupt:
        pass
