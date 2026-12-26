import pathlib, plistlib, sys

app, camera, team = sys.argv[1:]
client = 'org.lunabridge.Client'
extension = client + '.Camera'

def write(path, data):
    pathlib.Path(path).write_bytes(plistlib.dumps(data))

base = dict(CFBundleInfoDictionaryVersion='6.0', CFBundleVersion='20000',
            CFBundleShortVersionString='2.0.0', LSMinimumSystemVersion='13.0')
write(app + '/Info.plist', dict(base, CFBundleExecutable='LunaBridge', CFBundleName='LunaBridge',
    CFBundleIdentifier=client, CFBundlePackageType='APPL',
    NSCameraUsageDescription='Connect to the LunaBridge camera stream.',
    NSLocalNetworkUsageDescription='Receive live video from your Luna over Wi-Fi.',
    NSSystemExtensionUsageDescription='Publish LunaBridge as a virtual camera.'))
write(camera + '/Info.plist', dict(base, CFBundleExecutable='Camera', CFBundleName='LunaBridge Camera',
    CFBundleIdentifier=extension, CFBundlePackageType='SYSX',
    NSSystemExtensionUsageDescription='Publish LunaBridge as a virtual camera.',
    CMIOExtension={'CMIOExtensionMachServiceName': team + '.' + extension}))

def identity(bundle):
    return {'com.apple.application-identifier': team + '.' + bundle,
            'com.apple.developer.team-identifier': team}

write('out/Client.entitlements', {**identity(client), 'com.apple.developer.system-extension.install': True,
                                  'com.apple.security.device.camera': True})
write('out/Camera.entitlements', {**identity(extension), 'com.apple.security.app-sandbox': True,
                                  'com.apple.security.application-groups': [team + '.' + extension]})
write('out/Feed.entitlements', {'com.apple.security.cs.allow-jit': True})
