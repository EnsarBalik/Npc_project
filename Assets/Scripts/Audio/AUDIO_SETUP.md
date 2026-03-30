# NPC Audio System – Setup Guide

NPC için ses sistemi: ayak sesleri (randomize), ambient look sesleri (hışırtı + hmm), alert sesi, attack sesleri (randomize).

---

## 1. NPC'ye eklenecek Audio Component'leri

NPC root GameObject'ine şu component'leri ekle:

| Component | Ne işe yarar | Gerekli AudioClip'ler |
|-----------|--------------|------------------------|
| **AudioSource** | Tüm sesler için (zaten varsa kullan) | — |
| **FootstepAudioController** | Yürürken ayak sesi (randomize) | 5-6 ayak sesi clip'i |
| **AmbientLookAudioController** | Ambient look sırasında hışırtı + hmm | 1 rustle clip + 1 hmm clip |
| **AlertAudioController** | Player'ı görünce alert sesi | 1 alert clip (ünlem, gasp) |
| **AttackAudioController** | Attack sırasında vurma sesi (randomize) | 3-5 melee clip + 3-5 ranged clip |

Hepsi aynı GameObject'te olmalı (AudioSource ile birlikte).

---

## 2. AudioSource ayarları

- **Spatial Blend**: 3D ses istiyorsan 1.0, 2D ses istiyorsan 0.0
- **Volume**: 0.5-1.0 arası (Inspector'dan ayarla)
- **Loop**: OFF (sesler tek seferlik)

---

## 3. Ayak sesleri (FootstepAudioController)

### Setup:
1. NPC'ye **FootstepAudioController** ekle.
2. **Footstep Clips** alanına **5-6 farklı ayak sesi** AudioClip'i sürükle.
3. **Volume Variation** / **Pitch Variation** ayarla (varsayılan 0.15 / 0.1 iyi).

### Animator'da AnimationEvent:
- **Walk** ve **Run** animasyonlarını aç.
- Her ayak yere değdiğinde (örn. frame 10, 20) **AnimationEvent** ekle.
- Event fonksiyonu: **`OnFootstep()`**
- Bu event FootstepAudioController'daki `OnFootstep()` metodunu çağırır → randomize ses çalar.

---

## 4. Ambient Look sesleri (AmbientLookAudioController)

### Setup:
1. NPC'ye **AmbientLookAudioController** ekle.
2. **Rustle Clip**: Hışırtı sesi (kumaş, hareket) → ambient look başlarken çalar.
3. **Hmm Clip**: "Hmm" sesi (NPC düşünüyor) → ambient look sırasında %60 ihtimalle çalar.
4. **Rustle Volume** / **Hmm Volume** ayarla (varsayılan 0.5 / 0.7).
5. **Hmm Chance**: 0-1 arası (0.6 = %60 ihtimal).

**Otomatik çalışır** — AmbientLookState aktif olunca sesler çalar.

---

## 5. Alert sesi (AlertAudioController)

### Setup:
1. NPC'ye **AlertAudioController** ekle.
2. **Alert Clip**: Player'ı görünce çalacak ses (ünlem "!", gasp, "huh?").
3. **Alert Volume** ayarla (varsayılan 0.8).

**Otomatik çalışır** — RecognitionState başladığında (ilk görüş) ses çalar.

---

## 6. Attack sesleri (AttackAudioController)

### Setup:
1. NPC'ye **AttackAudioController** ekle.
2. **Melee Attack Clips**: 3-5 farklı melee vurma sesi (kılıç, yumruk, vb.).
3. **Ranged Attack Clips**: 3-5 farklı ranged sesi (ok, silah, vb.).
4. **Volume Variation** / **Pitch Variation** ayarla (varsayılan 0.15 / 0.1).

### Animator'da AnimationEvent:
- **MeleeAttack** animasyonunu aç.
- Vuruş anında (örn. frame 15) **AnimationEvent** ekle.
- Event fonksiyonu: **`OnMeleeAttackSound()`**

- **RangedAttack** animasyonunu aç.
- Atış anında (örn. frame 10) **AnimationEvent** ekle.
- Event fonksiyonu: **`OnRangedAttackSound()`**

Bu event'ler AttackAudioController'daki metodları çağırır → randomize ses çalar.

---

## 7. Özet Checklist

- [ ] NPC'de **AudioSource** var.
- [ ] **FootstepAudioController** eklendi + 5-6 ayak sesi clip'i atandı.
- [ ] Walk/Run animasyonlarına **OnFootstep()** AnimationEvent'leri eklendi.
- [ ] **AmbientLookAudioController** eklendi + rustle + hmm clip'leri atandı.
- [ ] **AlertAudioController** eklendi + alert clip'i atandı.
- [ ] **AttackAudioController** eklendi + melee/ranged clip'leri atandı.
- [ ] MeleeAttack animasyonuna **OnMeleeAttackSound()** AnimationEvent eklendi.
- [ ] RangedAttack animasyonuna **OnRangedAttackSound()** AnimationEvent eklendi.

---

## 8. Test

- **Ayak sesleri**: NPC yürüsün/koşsun → her adımda farklı ses çalmalı.
- **Ambient look**: NPC sakinken durup etrafa baksın → hışırtı + hmm sesi.
- **Alert**: Player'a yaklaş → NPC seni görünce alert sesi.
- **Attack**: NPC saldırsın → her saldırıda farklı vurma sesi.

Tüm sesler randomize, tekrar etmiyor.
