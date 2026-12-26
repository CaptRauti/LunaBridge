import Cocoa
import SystemExtensions
import CoreImage
import CoreMedia

final class Client: NSObject, NSApplicationDelegate, OSSystemExtensionRequestDelegate {
    let window = NSWindow(contentRect: NSRect(x: 0, y: 0, width: 720, height: 520), styleMask: [.titled, .closable, .miniaturizable], backing: .buffered, defer: false)
    var controls: FileHandle?
    lazy var keys = ["Left", "Right", "Up", "Down", "Center", "1x", "2x", "4x"].map { button($0, #selector(ptz(_:))) }
    let host = NSTextField(string: "192.168.42.1")
    let status = NSTextField(labelWithString: "Ready")
    let preview = NSImageView()
    let context = CIContext()
    var process: Process?
    var sink: Sink?
    func applicationDidFinishLaunching(_ notification: Notification) {
        let row = NSStackView(views: [host, button("Start", #selector(start)), button("Stop", #selector(stop))])
        host.widthAnchor.constraint(greaterThanOrEqualToConstant: 170).isActive = true
        if hasExtension {
            row.addArrangedSubview(button("Enable camera", #selector(enable)))
            row.addArrangedSubview(button("Remove", #selector(removeCamera)))
        } else {
            status.stringValue = "Preview only • Join camera Wi-Fi, enter the camera IP and press Start."
        }
        row.orientation = .horizontal
        row.frame = NSRect(x: 20, y: 470, width: 680, height: 32)
        let pad = NSStackView(views: keys)
        pad.orientation = .horizontal
        pad.frame = NSRect(x: 20, y: 420, width: 680, height: 32)
        keys.forEach { $0.isEnabled = false }
        window.isReleasedWhenClosed = false
        window.contentView?.addSubview(pad)
        preview.frame = NSRect(x: 40, y: 45, width: 640, height: 360)
        status.frame = NSRect(x: 20, y: 10, width: 680, height: 24)
        for view in [row, preview, status] as [NSView] { window.contentView?.addSubview(view) }
        window.title = hasExtension ? "LunaBridge 2.0" : "LunaBridge 2.0 — macOS Preview 1"
        window.center()
        window.makeKeyAndOrderFront(nil)
        NSApp.activate(ignoringOtherApps: true)
    }
    func button(_ title: String, _ action: Selector) -> NSButton { NSButton(title: title, target: self, action: action) }
    func applicationShouldTerminateAfterLastWindowClosed(_ sender: NSApplication) -> Bool { true }
    func applicationWillTerminate(_ notification: Notification) { stop() }
    @objc func ptz(_ sender: NSButton) {
        guard let controls, process?.isRunning == true else { return }
        do { try controls.write(contentsOf: Data((sender.title + "\n").utf8)) }
        catch { stop(); status.stringValue = error.localizedDescription }
    }
    @objc func stop() {
        keys.forEach { $0.isEnabled = false }
        try? controls?.close() // EOF lets Feed finish a stick release before disconnecting
        controls = nil
        process = nil
        sink = nil
        preview.image = nil
        status.stringValue = "Stopped"
    }
    @objc func start() {
        guard process == nil else { return }
        guard let ffmpeg = ["/opt/homebrew/bin/ffmpeg", "/usr/local/bin/ffmpeg"].first(where: { FileManager.default.isExecutableFile(atPath: $0) }) else { status.stringValue = "Install FFmpeg first"; return }
        let p = Process(), pipe = Pipe()
        p.executableURL = Bundle.main.bundleURL.appendingPathComponent("Contents/Helpers/Feed")
        let input = Pipe()
        p.standardInput = input
        p.arguments = [host.stringValue, "6666", ffmpeg, "--ptz"]
        p.standardOutput = pipe
        do { try p.run() } catch { status.stringValue = error.localizedDescription; return }
        process = p
        controls = input.fileHandleForWriting
        let camera = Sink()
        if hasExtension && camera.open() { sink = camera }
        status.stringValue = "Connecting..."
        DispatchQueue.global(qos: .userInitiated).async { [context] in
            let reader = pipe.fileHandleForReading
            while p.isRunning {
                var data = Data()
                while data.count < Video.bytes {
                    let chunk = reader.readData(ofLength: Video.bytes - data.count)
                    if chunk.isEmpty { break }
                    data.append(chunk)
                }
                guard let sample = Video.sample(data), let pixel = CMSampleBufferGetImageBuffer(sample) else { break }
                let image = CIImage(cvPixelBuffer: pixel)
                let cg = context.createCGImage(image, from: image.extent)
                DispatchQueue.main.sync {
                    guard self.process === p else { return }
                    self.keys.forEach { $0.isEnabled = true }
                    self.sink?.send(sample)
                    self.status.stringValue = !self.hasExtension ? "Live preview • 720p • Video only" : (self.sink == nil ? "Preview only - enable camera, then restart feed" : "Live - LunaBridge")
                    self.preview.image = cg.map { NSImage(cgImage: $0, size: .zero) }
                }
            }
            reader.closeFile()
            DispatchQueue.main.async {
                if self.process === p { self.stop(); self.status.stringValue = "Feed ended - check camera and FFmpeg" }
            }
        }
    }
    let identifier = "org.lunabridge.Client.Camera"
    lazy var hasExtension = FileManager.default.fileExists(atPath: Bundle.main.bundleURL.appendingPathComponent("Contents/Library/SystemExtensions/\(identifier).systemextension").path)
    @objc func enable() { submit(.activationRequest(forExtensionWithIdentifier: identifier, queue: .main)) }
    @objc func removeCamera() { stop(); submit(.deactivationRequest(forExtensionWithIdentifier: identifier, queue: .main)) }
    func submit(_ request: OSSystemExtensionRequest) { request.delegate = self; OSSystemExtensionManager.shared.submitRequest(request) }
    func requestNeedsUserApproval(_ request: OSSystemExtensionRequest) { status.stringValue = "Approve in System Settings" }
    func request(_ request: OSSystemExtensionRequest, didFailWithError error: Error) { status.stringValue = error.localizedDescription }
    func request(_ request: OSSystemExtensionRequest, didFinishWithResult result: OSSystemExtensionRequest.Result) { status.stringValue = result == .completed ? "Done - restart feed" : "Restart macOS" }
    func request(_ request: OSSystemExtensionRequest, actionForReplacingExtension existing: OSSystemExtensionProperties, withExtension ext: OSSystemExtensionProperties) -> OSSystemExtensionRequest.ReplacementAction { .replace }
}
signal(SIGPIPE, SIG_IGN)
let app = NSApplication.shared
let client = Client()
app.setActivationPolicy(.regular)
app.delegate = client
app.run()
