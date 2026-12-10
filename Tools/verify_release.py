"""Source/data validation, not a Unity build or phone test. Run from project root."""
import csv,json,re,struct
from pathlib import Path
r=Path(__file__).resolve().parents[1]
t=json.loads((r/'Assets/Resources/Release/UIStrings.json').read_text())
assert len({e['en'] for e in t['entries']})==len(t['entries'])
for e in t['entries']: assert all(e.get(k) for k in ['en','ru','kk']),e
for p in t['patterns']:
 regex=re.compile(p['expression'])
 for lang in ['ru','kk']:
  assert all(int(n)<regex.groups for n in re.findall(r'\{(\d+)\}',p[lang]))
for lang in ['en','ru','kk']:
 d=json.loads((r/'Store/Listings.json').read_text())[lang]
 assert len(d['name'])<=30 and len(d['short'])<=80 and len(d['full'])<=4000
for name,size,kind in [('Icon512.png',(512,512),6),('FeatureGraphic1024x500.png',(1024,500),2)]:
 b=(r/'Store'/name).read_bytes();assert b[:8]==b'\x89PNG\r\n\x1a\n';assert struct.unpack('>II',b[16:24])==size;assert b[25]==kind
m=json.loads((r/'Packages/manifest.json').read_text())
for name in ['com.google.ads.mobile','com.unity.external-dependency-manager']:
 assert m['dependencies'][name]=='file:'+name
 assert (r/'Packages'/name/'package.json').exists()
s=(r/'Assets/Scripts/Release/ReleaseAdsMobile.cs').read_text()
ids=re.findall(r'ca-app-pub-[0-9]+/[0-9]+',s)
assert len(ids)==6 and all(v.startswith('ca-app-pub-3940256099942544/') for v in ids)
assert 'Policy.EarnReward' not in s # the earned handler is in ReleaseAds.ShowReward only
assert 'https://' in (r/'Assets/Resources/Release/PrivacyUrl.txt').read_text()
assert len(list((r/'Store/ReferenceScreenshots_v13').glob('*.png')))>=4
qa=list(csv.DictReader((r/'Docs/Release/QA_MATRIX.csv').open()))
assert all(x['status']=='PENDING' for x in qa), 'Update this validator if real QA is later recorded.'
assert not list(r.rglob('*.jks')) and not list(r.rglob('*.keystore'))
print('PASS: translations, patterns, listing limits, graphics, embedded packages, six demo ad units, public URL, four reference images and explicit pending device evidence.')
print('No Unity compilation, phone run, FPS measurement or native ad request is implied.')
