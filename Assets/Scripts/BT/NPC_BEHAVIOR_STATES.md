# NPC Behavior Tree – Hangi "State"lere Giriyor?

Root bir **Selector**: Yukarıdan aşağı sırayla dener, ilk başarılı/Running olan dal çalışır.

---

## 1. **MeleeAttack** (Yakın saldırı)
- **Koşullar:** Hedef görüşte (LOS) + Melee menzilde + Melee cooldown hazır
- **Yapılan:** Melee saldırı animasyonu, cooldown set edilir
- **Ne zaman:** Player yakın (melee range içinde) ve cooldown bitmiş

---

## 2. **RangedAttack** (Uzaktan saldırı)
- **Koşullar:** LOS + Ranged menzilde + Ranged cooldown hazır
- **Yapılan:** Ranged atış animasyonu
- **Not:** RangedRange = 0 ise bu dal fiilen hiç geçmez (mesafe ≤ 0 gerekir)

---

## 3. **Chase** (Takip)
- **Koşullar:** Hedef var + LOS
- **Yapılan:** `MoveTo(hedef)` ile player’a doğru koşar; menzile girince Success döner, agent durur
- **Ne zaman:** Player görünüyor ama melee/ranged menzilde değil → **takip etmesi gereken durum**

---

## 4. **Strafe** (Etrafında dolaşma)
- **Koşullar:** Hedef var + **Ranged menzilde** (RangedRange içinde)
- **Yapılan:** Hedefin etrafında orbit noktasına gider (dolaşma hissi)
- **Not:** RangedRange = 0 ise pratikte hiç geçmez. RangedRange > 0 (örn. 15) ise melee dışında ama “ranged içinde” kalınca bu çalışır → **dolaşma buradan gelebilir**

---

## 5. **MoveToLastKnown** (Son görülen yere gitme)
- **Koşullar:** Hedef var + **LostTargetTimeout** (hedefi belirli süredir göremiyor) + Hafızada son pozisyon var
- **Yapılan:** Son görülen noktaya gider
- **Ne zaman:** Player kayboldu (duvar arkası vs.), timeout doldu

---

## 6. **InvestigateNoise** (Sese gitme)
- **Koşullar:** Duyulabilir ses (StimulusSystem’de ses var, menzil/yaş uygun)
- **Yapılan:** Sesin pozisyonuna gider

---

## 7. **Patrol** (Devriye)
- **Koşullar:** Yukarıdaki hiçbiri çalışmazsa
- **Yapılan:** NavMesh üzerinde rastgele noktalara gider

---

## Player uzaklaşınca neden “dolaşma” olabilir?

- **Chase** çalışmalı: LOS + hedef var → Chase → `MoveTo(player)`.
- Eğer **Strafe** çalışıyorsa: RangedRange > 0 ve mesafe “ranged içinde” sayılıyorsa Strafe seçilir, Chase’e hiç gelinmez → NPC takip etmek yerine etrafında dolaşır.
- **RangedRange = 0** verdiğinde builder’da Strafe’i tamamen devre dışı bırakıyoruz; böylece sadece Chase çalışır.

---

## Hata ayıklama

1. NPC’de **Behavior Tree Runner** → **Show Debug Overlay** işaretle.
2. Play modda ekranda **Current path** satırına bak: `[0] Selector, [1] Chase, [2] ChaseAction` gibi – hangi dalın çalıştığı buradan belli olur.
3. Player’ı uzaklaştır; **dolaşmaya başladığı anda** overlay’de path’e bak:
   - **Chase / ChaseAction** görünüyorsa → Chase çalışıyor, sorun hareket/animasyon veya başka bir script’te olabilir.
   - **StrafeAroundTarget** görünüyorsa → Strafe seçiliyor; RangedRange’i 0 yapıp Strafe’i kapatmak gerekir (builder’da yapıyoruz).
   - **Patrol** veya **MoveToLastKnown** görünüyorsa → LOS veya hedef kayboluyor demektir; perception/timeout değerlerine bakılmalı.

Bu dosyayı projede referans için tutabilirsin; hata bulunca hangi state’te olduğunu bu listeyle eşleştirirsin.
