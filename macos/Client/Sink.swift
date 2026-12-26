import Foundation
import CoreMediaIO
import CoreMedia

final class Sink {
    private var stream: CMIOStreamID = 0
    private var queue: CMSimpleQueue?
    private func ids(_ object: CMIOObjectID, _ selector: CMIOObjectPropertySelector) -> [UInt32] {
        var address = CMIOObjectPropertyAddress(mSelector: selector, mScope: UInt32(kCMIOObjectPropertyScopeGlobal), mElement: 0)
        var bytes: UInt32 = 0
        guard CMIOObjectGetPropertyDataSize(object, &address, 0, nil, &bytes) == 0, bytes > 0, bytes % 4 == 0 else { return [] }
        var ids = [UInt32](repeating: 0, count: Int(bytes) / 4)
        var used: UInt32 = 0
        let status = ids.withUnsafeMutableBytes {
            CMIOObjectGetPropertyData(object, &address, 0, nil, bytes, &used, $0.baseAddress!)
        }
        return status == 0 ? Array(ids.prefix(Int(used) / 4)) : []
    }
    func open() -> Bool {
        for device in ids(CMIOObjectID(kCMIOObjectSystemObject), UInt32(kCMIOHardwarePropertyDevices)) {
            var address = CMIOObjectPropertyAddress(mSelector: UInt32(kCMIODevicePropertyDeviceUID), mScope: UInt32(kCMIOObjectPropertyScopeGlobal), mElement: 0)
            var uid: Unmanaged<CFString>?
            var used: UInt32 = 0
            guard CMIOObjectGetPropertyData(device, &address, 0, nil, UInt32(MemoryLayout.size(ofValue: uid)), &used, &uid) == 0,
                  let value = uid?.takeRetainedValue(), (value as String).uppercased() == "D3DB37C0-C107-4011-AC42-7BC619D260A0" else { continue }
            for id in ids(device, UInt32(kCMIODevicePropertyStreams)) where ids(id, UInt32(kCMIOStreamPropertyDirection)).first == 0 {
                var result: Unmanaged<CMSimpleQueue>?
                guard CMIOStreamCopyBufferQueue(id, { _, _, _ in }, nil, &result) == 0,
                      let q = result?.takeRetainedValue(), CMIODeviceStartStream(device, id) == 0 else { continue }
                stream = id
                queue = q
                deviceID = device
                return true
            }
        }
        return false
    }
    private var deviceID: CMIODeviceID = 0
    func send(_ sample: CMSampleBuffer) {
        guard let queue, queue.count < queue.capacity else { return }
        let retained = Unmanaged.passRetained(sample)
        do { try queue.enqueue(UnsafeRawPointer(retained.toOpaque())) }
        catch { retained.release() }
    }
    deinit { if stream != 0 { CMIODeviceStopStream(deviceID, stream) } }
}
