import Foundation
import CoreMediaIO
import CoreMedia
import CoreVideo

final class Endpoint: NSObject, CMIOExtensionStreamSource {
    let formats = [CMIOExtensionStreamFormat(formatDescription: Video.format,
        maxFrameDuration: Video.duration, minFrameDuration: Video.duration, validFrameDurations: nil)]
    let sink: Bool
    var stream: CMIOExtensionStream!
    var target: CMIOExtensionStream?
    private var timer: DispatchSourceTimer?
    private var pending = false
    private var generation = 0
    private var writer: CMIOExtensionClient?

    init(sink: Bool) {
        self.sink = sink
        super.init()
        let id = sink ? "D3DB37C0-C107-4011-AC42-7BC619D260A2" : "D3DB37C0-C107-4011-AC42-7BC619D260A1"
        stream = CMIOExtensionStream(localizedName: sink ? "LunaBridge Feed" : "LunaBridge",
            streamID: UUID(uuidString: id)!, direction: sink ? .sink : .source, clockType: .hostTime, source: self)
    }
    var availableProperties: Set<CMIOExtensionProperty> {
        var keys: Set<CMIOExtensionProperty> = [.streamActiveFormatIndex, .streamFrameDuration]
        if sink { keys.formUnion([.streamSinkBufferQueueSize, .streamSinkBuffersRequiredForStartup]) }
        return keys
    }
    func streamProperties(forProperties keys: Set<CMIOExtensionProperty>) throws -> CMIOExtensionStreamProperties {
        let p = CMIOExtensionStreamProperties(dictionary: [:])
        p.activeFormatIndex = 0
        p.frameDuration = Video.duration
        if sink { p.sinkBufferQueueSize = 3; p.sinkBuffersRequiredForStartup = 1 }
        return p
    }
    func setStreamProperties(_ properties: CMIOExtensionStreamProperties) throws {}
    func authorizedToStartStream(for client: CMIOExtensionClient) -> Bool {
        guard sink else { return true }
        guard writer == nil, client.signingID == "org.lunabridge.Client" else { return false }
        writer = client
        return true
    }
    func startStream() throws {
        guard sink, let client = writer else { return }
        let clock = DispatchSource.makeTimerSource(queue: .main)
        clock.schedule(deadline: .now(), repeating: .milliseconds(16))
        let session = generation
        clock.setEventHandler { [weak self] in self?.pull(client, session) }
        timer = clock
        clock.resume()
    }
    func stopStream() throws {
        timer?.cancel()
        timer = nil
        writer = nil
        generation &+= 1
        pending = false
    }
    private func pull(_ client: CMIOExtensionClient, _ session: Int) {
        guard session == generation, !pending, client === writer else { return }
        pending = true
        stream.consumeSampleBuffer(from: client) { [weak self] sample, seq, flags, _, _ in
            DispatchQueue.main.async {
                guard let self, self.generation == session else { return }
                self.pending = false
                guard self.writer === client, let sample else { return }
                let ns = DispatchTime.now().uptimeNanoseconds
                if let pixel = CMSampleBufferGetImageBuffer(sample), CVPixelBufferGetWidth(pixel) == Video.width,
                   CVPixelBufferGetHeight(pixel) == Video.height, CVPixelBufferGetPixelFormatType(pixel) == Video.type,
                   let target = self.target, !target.streamingClients.isEmpty {
                    target.send(sample, discontinuity: flags, hostTimeInNanoseconds: ns)
                }
                self.stream.notifyScheduledOutputChanged(CMIOExtensionScheduledOutput(sequenceNumber: seq, hostTimeInNanoseconds: ns))
            }
        }
    }
}

final class Camera: NSObject, CMIOExtensionProviderSource, CMIOExtensionDeviceSource {
    let input = Endpoint(sink: true), output = Endpoint(sink: false)
    lazy var provider = CMIOExtensionProvider(source: self, clientQueue: .main)
    lazy var device = CMIOExtensionDevice(localizedName: "LunaBridge", deviceID: UUID(uuidString: "D3DB37C0-C107-4011-AC42-7BC619D260A0")!, legacyDeviceID: nil, source: self)
    func start() throws {
        input.target = output.stream
        try device.addStream(output.stream)
        try device.addStream(input.stream)
        try provider.addDevice(device)
        CMIOExtensionProvider.startService(provider: provider)
    }
    var availableProperties: Set<CMIOExtensionProperty> { [] }
    func connect(to client: CMIOExtensionClient) throws {}
    func disconnect(from client: CMIOExtensionClient) {}
    func providerProperties(forProperties keys: Set<CMIOExtensionProperty>) throws -> CMIOExtensionProviderProperties {
        CMIOExtensionProviderProperties(dictionary: [:])
    }
    func setProviderProperties(_ properties: CMIOExtensionProviderProperties) throws {}
    func deviceProperties(forProperties keys: Set<CMIOExtensionProperty>) throws -> CMIOExtensionDeviceProperties {
        CMIOExtensionDeviceProperties(dictionary: [:])
    }
    func setDeviceProperties(_ properties: CMIOExtensionDeviceProperties) throws {}
}
let camera = Camera()
try camera.start()
CFRunLoopRun()
