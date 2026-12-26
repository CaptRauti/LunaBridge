import Foundation
import CoreMedia
import CoreVideo

enum Video {
    static let width = 1280, height = 720
    static let bytes = width * height * 3 / 2
    static let type = kCVPixelFormatType_420YpCbCr8BiPlanarVideoRange
    static let duration = CMTime(value: 1, timescale: 30)
    static let format: CMVideoFormatDescription = {
        var result: CMVideoFormatDescription?
        precondition(CMVideoFormatDescriptionCreate(allocator: nil, codecType: type,
            width: Int32(width), height: Int32(height), extensions: nil, formatDescriptionOut: &result) == 0)
        return result!
    }()

    static func sample(_ data: Data) -> CMSampleBuffer? {
        guard data.count == bytes else { return nil }
        var output: CVPixelBuffer?
        let attrs = [kCVPixelBufferIOSurfacePropertiesKey as String: [String: Any]()] as CFDictionary
        guard CVPixelBufferCreate(nil, width, height, type, attrs, &output) == 0,
              let pixel = output, CVPixelBufferLockBaseAddress(pixel, []) == 0 else { return nil }
        data.withUnsafeBytes { (raw: UnsafeRawBufferPointer) in
            var source = raw.baseAddress!
            for plane in 0...1 {
                let base = CVPixelBufferGetBaseAddressOfPlane(pixel, plane)!
                let stride = CVPixelBufferGetBytesPerRowOfPlane(pixel, plane)
                for row in 0..<CVPixelBufferGetHeightOfPlane(pixel, plane) {
                    memcpy(base.advanced(by: row * stride), source, width)
                    source = source.advanced(by: width)
                }
            }
        }
        CVPixelBufferUnlockBaseAddress(pixel, [])
        var timing = CMSampleTimingInfo(duration: duration,
            presentationTimeStamp: CMClockGetTime(CMClockGetHostTimeClock()), decodeTimeStamp: .invalid)
        var buffer: CMSampleBuffer?
        guard CMSampleBufferCreateReadyWithImageBuffer(allocator: nil, imageBuffer: pixel,
            formatDescription: format, sampleTiming: &timing, sampleBufferOut: &buffer) == 0 else { return nil }
        return buffer
    }
}
