"""Exercise the real helper and decoder without a camera or a signed app."""
import pathlib, subprocess, shutil, tempfile, time, socket

root = pathlib.Path(__file__).resolve().parents[1]
mock = root / 'src/LunaBridge.Mock.Cli/bin/Release/net8.0/LunaBridge.Mock.Cli.dll'
fixture = root / 'tests/LunaBridge.Core.Tests/TestData/preview.hevc'
feed = root / 'macos/Feed/bin/Release/net8.0/Feed.dll'
with socket.socket() as sock:
    sock.bind(('127.0.0.1', 0))
    port = str(sock.getsockname()[1])
with tempfile.TemporaryFile() as frames, tempfile.TemporaryFile() as log:
    jobs = []
    try:
        jobs.append(subprocess.Popen(['dotnet', mock, '--loop', '--port', port, '--hevc', fixture]))
        ffmpeg = shutil.which('ffmpeg')
        assert ffmpeg
        helper = subprocess.Popen(['dotnet', feed, '127.0.0.1', port, ffmpeg, '--ptz'],
                                  stdin=subprocess.PIPE, stdout=frames, stderr=log)
        jobs.append(helper)
        size = 1280 * 720 * 3 // 2
        deadline = time.monotonic() + 30
        import os
        while os.fstat(frames.fileno()).st_size < 3 * size:
            assert all(p.poll() is None for p in jobs), 'mock or helper exited'
            assert time.monotonic() < deadline, 'NV12 timeout'
            time.sleep(.05)
        commands = ['Left', 'Right', 'Up', 'Down', 'Center', '2x', 'invalid']
        before = os.fstat(frames.fileno()).st_size
        helper.communicate(('\n'.join(commands) + '\n').encode(), timeout=12)
        log.seek(0)
        report = log.read().decode(errors='replace')
        assert helper.returncode == 0, report
        assert [s for s in report.splitlines() if s.startswith('PTZ ')] == [
            'PTZ sent ' + c for c in commands[:-1]] + ['PTZ rejected invalid'], report
        assert 'read back 2x' in report, report
        assert os.fstat(frames.fileno()).st_size >= before + size
        print('PTZ: four stick pulses with release, center, mock zoom readback 2x, rejection and EOF OK')
    finally:
        for p in reversed(jobs):
            p.terminate()
            try: p.wait(6)
            except subprocess.TimeoutExpired:
                p.kill()
                p.wait()
    frames.seek(0)
    for _ in range(3):
        frame = frames.read(size)
        assert len(frame) == size and len(set(frame[:1280*720])) > 8
    print('TCP -> CameraLink -> FFmpeg -> 3 non-flat NV12 frames OK')
