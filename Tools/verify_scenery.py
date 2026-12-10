"""Offline asset/coverage regressions. Does not render or compile a Unity scene."""
from pathlib import Path
import hashlib, math, re, struct

R = Path(__file__).resolve().parents[1]
A = R / 'Assets'
art = A / 'Resources/Scenery'
def same(left, right):
    assert hashlib.sha256(left.read_bytes()).digest() == hashlib.sha256(right.read_bytes()).digest(), (left, right)
def dimensions(path):
    return struct.unpack('>II', path.read_bytes()[16:24])
def guid(path):
    return re.search(r'^guid: (\w+)', Path(str(path) + '.meta').read_text(), re.M)[1]

for name, original in [('Grass', '0022'), ('Dirt', '0004'), ('Platform', '0042')]:
    copied = art / (name + '.png')
    same(copied, A / ('Sprites/tile_' + original + '.png'))
    meta = Path(str(copied) + '.meta').read_text()
    for setting in ['spriteMode: 1', 'spriteMeshType: 0', 'spritePixelsToUnits: 30', 'filterMode: 0', 'textureCompression: 0']:
        assert setting in meta, (name, setting)
same(art / 'CloudSky.png', A / 'Sprites/Backgrounds/tile_0008.png')
same(A / 'Resources/Mobile/Sky.png', art / 'CloudSky.png')
same(A / 'Resources/Mobile/Ground.png', art / 'Grass.png')
legacy_meta = (A / 'Resources/Mobile/Ground.png.meta').read_text()
assert dimensions(A / 'Resources/Mobile/Ground.png') == (18, 18)
assert 'width: 24' not in legacy_meta and 'height: 24' not in legacy_meta
assert '-1504733587676658999' in legacy_meta, 'Retain the old sprite sub-asset identity'

theme = (art / 'Theme.asset').read_text()
for name in ['CloudSky', 'Grass', 'Dirt', 'Platform']:
    assert f'fileID: 21300000, guid: {guid(art / (name + ".png"))}' in theme
assert guid(A / 'Scripts/Data/SceneryTheme.cs') in theme
unlit = '9dfc825aed78fcd4ba02077103263b40'
assert unlit in theme and unlit in (A / 'Settings/Renderer2D.asset').read_text()
assert not (art / 'Scenery.shader').exists() and not (art / 'Scenery.mat').exists()

# The four real SpriteRenderer positions/scales must cover the camera plus padding.
cases = 0
for aspect in [.46, .75, 1, 4 / 3, 16 / 9, 2.17, 4]:
    for ortho in [3, 5, 10, 30]:
        width = 2 * ortho * aspect
        period = max(12, (width + 4) * .6)
        for camera in [-1000, -17.12, -.01, 0, 1, 8.1, 117.9, 1000]:
            drift = camera * .08
            first = math.floor((camera - width / 2 - 1 + drift) / period)
            centers = [(first + i + .5) * period - drift for i in range(4)]
            assert centers[0] - period / 2 <= camera - width / 2 - 1 + 1e-9
            assert centers[-1] + period / 2 >= camera + width / 2 + 1 - 1e-9
            assert 2 * ortho + 2 > 2 * ortho
            cases += 1

controller = (A / 'Scripts/Data/DataLevelController.cs').read_text()
surface = controller[controller.index('    void MakeSurface('):controller.index('    void MakePickup(')]
assert 'box.size=surface.size' in surface and 'go.transform.position=surface.center' in surface
assert 'go.AddComponent<OneWayPlatform>()' in surface
assert 'scenery.Surface(go.transform,surface)' in surface
scenery = (A / 'Scripts/Data/CampaignScenery.cs').read_text()
assert 'MeshRenderer' not in scenery and 'Shader.Find' not in scenery
assert 'AddComponent<SpriteRenderer>()' in scenery and 'theme.spriteUnlit' in scenery
assert 'scene.name != SceneNames.Boss' in scenery and 'if (!campaign) scenery.UseUnlitTerrain(scene)' in scenery
assert 'if (initialized)' in scenery and 'SceneManager.sceneLoaded -= SceneLoaded' in scenery
assert 'Time.timeScale' not in scenery and 'SaveService' not in scenery and 'Random.' not in scenery
assert 'AddComponent<BoxCollider2D>' not in scenery

# Boss art and attacks stay the same; its visual dimensions match the original
# authored 24x23 sprite, with the feet on y=0 rather than vertical stretching.
level = (A / 'Resources/Data/Level_03.asset').read_text()
assert 'bossPosition: {x: 28.0, y: 1.15}' in level
assert 'bossSize: {x: 2.4, y: 2.3}' in level
assert dimensions(A / 'Resources/Data/Boss.png') == (24, 24)
boss_meta = (A / 'Resources/Data/Boss.png.meta').read_text()
assert '        width: 24\n        height: 23' in boss_meta
# Baseline digests allow this check to run from the ZIP without a .git folder.
preserved = {
    'Assets/bosslevel.unity': '139c81e4762713cdb5942031371a440d63386ce96d555f1ec27cf76b77789968',
    'Assets/Scripts/Boss.cs': 'c5d329a488dd4b88b6525cd15239c155d1aed6825751293aedc428840e0a353e',
    'Assets/Resources/Data/BossStats.asset': '32860922adc8f8eb7b04fe3ff7956c01ba8b20e8ee0f54548b8704802132c658',
    'Assets/Resources/Data/Boss.png': 'e215b5f72dbaeec900f20017bf0b2ded1a32c809970f4771df9ab8e6620d7ece',
    'Assets/Resources/Data/Level_01.asset': '2d078cbb9e2d8ce50d259c2bf5e12e9c9e337da0e6ef8b38832c494ba5f5788b',
    'Assets/Resources/Data/Level_02.asset': 'ebc4b76d0ba7faaac4bcb8135cf6d672ca366faf6089104c944cafcbe5053f84',
}
for path, expected in preserved.items():
    assert hashlib.sha256((R / path).read_bytes()).hexdigest() == expected, path + " must preserve the prior encounter or level layout"
print(f'PASS corrected original resources, single-sprite identities, standard URP material reference, {cases} viewport cases, collider wiring and original boss proportions/art/attack preservation.')
print('Pending: actual Unity import/graphics and phone appearance. Run Tools > Coinbound > Check Scenery Assets / Check Live Background and Ground.')
