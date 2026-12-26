import Foundation
import CoreMedia
import CoreVideo

precondition(Video.sample(Data(count: Video.bytes - 1)) == nil)
precondition(Video.sample(Data(count: Video.bytes + 1)) == nil)
var data = Data(repeating: 16, count: Video.width * Video.height)
data.append(Data(repeating: 128, count: Video.bytes - data.count))
let sample = Video.sample(data)!
precondition(CMSampleBufferGetPresentationTimeStamp(sample).isValid)
let pixel = CMSampleBufferGetImageBuffer(sample)!
precondition(CVPixelBufferGetPlaneCount(pixel) == 2)
precondition(CVPixelBufferLockBaseAddress(pixel, .readOnly) == 0)
for i in 0...1 {
    let last = (CVPixelBufferGetHeightOfPlane(pixel, i) - 1) * CVPixelBufferGetBytesPerRowOfPlane(pixel, i) + Video.width - 1
    let value = CVPixelBufferGetBaseAddressOfPlane(pixel, i)!.load(fromByteOffset: last, as: UInt8.self)
    precondition(value == (i == 0 ? 16 : 128))
}
CVPixelBufferUnlockBaseAddress(pixel, .readOnly)
print("NV12 sample checks passed")
