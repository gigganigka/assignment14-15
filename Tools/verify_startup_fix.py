"""Regression guards for the actual startup/interface source wiring."""
from pathlib import Path
R=Path(__file__).resolve().parents[1]
def read(p):return (R/p).read_text()
s=read('Assets/Scripts/Mobile/MobileGameUI.cs');build=s[s.index('    public void Build('):s.index('    static void ConfigureEventSystem')]
assert 'GameObject[] previous='in build
assert build.index('BuildJuiceDiagnostics(sceneName)')<build.index('old.gameObject.SetActive(false)')
assert build.index('BuildJuiceDiagnostics(sceneName)')<build.index('old.SetActive(false)')
assert 'staged.SetActive(false)'in build and 'interfaceRoot=staged;staged.SetActive(true);ready=true;'in build
assert '!transform.IsChildOf(old.transform)'in build,'Never disable an ancestor holding the active interface'
install=s[s.index('public static MobileGameUI Install'):s.index('public void Build')]
assert install.index('ui.gameObject.SetActive(true)')<install.index('ui.Build(scene.name)')
boot=read('Assets/Scripts/Mobile/CoinboundStartup.cs')
assert 'RuntimeInitializeLoadType.AfterSceneLoad'in boot
assert 'return MobileGameUI.IsGameScene(scene)?scene:SceneNames.MainMenu'in boot
assert '!MobileGameUI.Instance.IsReady'in boot and 'void OnGUI()'in boot
editor=read('Assets/Editor/CoinboundStartupTools.cs')
assert 'EditorSceneManager.playModeStartScene='in editor and 'Assets/mainmenu.unity'in editor
sound=read('Assets/Scripts/Audio/SoundPass.cs');method=sound[sound.index('public void ResumeFromGesture'):sound.index('public void ApplyVolumes')]
assert 'music[i].isPlaying' in method and 'ApplyVolumes()'in method
assert 'SaveService.Data.musicVolume='not in method and 'SaveService.Write()'not in method,'Audio gesture must not reset saved volume'
print('PASS startup routing, UI commit order/ancestor protection/activation, emergency diagnostics and volume-preserving audio recovery source guards.')
print('Pending: Unity import, actual empty-scene/Remote play and iPhone Safari audio tests.')
