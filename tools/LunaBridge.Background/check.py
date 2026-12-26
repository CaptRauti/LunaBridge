"""CPU smoke test with real weights and isolated Windows mappings."""
from contextlib import closing
import sys
import uuid
import cv2
import numpy as np
import ring
from background import Effects

fx = Effects(sys.argv[1])
photo = cv2.imread(sys.argv[2])
assert photo is not None and photo.shape == (512, 512, 3)
mask = fx.mask(photo)
print('face, wall:', mask[40, 83], mask[10, 10])
assert mask[40, 83] > .9 and mask[10, 10] < .1
black = np.zeros_like(photo)
changed = fx.apply(photo, replacement=black)
assert changed[25, 25].max() < 5
assert np.array_equal(changed[110, 220], photo[110, 220])
blur = fx.apply(photo, blur=True)
assert cv2.Laplacian(blur[:80, :80], cv2.CV_32F).var() < cv2.Laplacian(photo[:80, :80], cv2.CV_32F).var()/2
assert np.array_equal(blur[110, 220], photo[110, 220])
frame = np.zeros((720, 1280, 3), np.uint8)
frame[150:662, 80:592] = photo
ring.OUTPUT = 'BgTest' + uuid.uuid4().hex
with closing(ring.Ring(size=(1280, 720))) as src, closing(ring.Ring(ring.OUTPUT)) as reader:
    ring.OUTPUT += 'Out'
    with closing(ring.Ring(size=src.size)) as dst, closing(ring.Ring(ring.OUTPUT)) as sink:
        for i in range(10):
            src.write(frame, 123, i)
            item = reader.read()
            assert item is not None and reader.read() is None
            out = fx.apply(item[0], blur=True, auto=True)
            dst.write(out, *item[1:])
            result = sink.read()
            assert result is not None and result[1:] == (123, i)
            assert cv2.norm(out, result[0], cv2.NORM_L1)/out.size < 5
        print('crop:', fx.crop)
        assert fx.crop[0] < .45 and fx.crop[2] < .95
        assert not np.array_equal(out, frame)
print('OK')
