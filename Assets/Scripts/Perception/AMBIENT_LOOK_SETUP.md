# Ambient Look – NPC Setup

Ambient Look (durup etrafa bakma: el alna, kafa FOV sweep) için NPC üzerinde olması gerekenler.

---

## 1. Zaten olması gerekenler (genelde var)

- **BehaviorTreeRunner** (blackboard)
- **NavAgentWrapper** + **NavMeshAgent**
- **Animator**
- **LookAtIK** (bakış IK)

Bunlar yoksa ekle.

---

## 2. Ambient Look için eklemen gereken script’ler

NPC root’una (veya aynı GameObject’e) **şu 3 component’i** ekle:

| Component | Ne işe yarar |
|-----------|----------------|
| **AmbientLookController** | Sakinken ara ara durdurup “etrafa bak” moduna geçirir; blackboard’a `AmbientLookState` yazar. |
| **AmbientLookSweepController** | Bu modda LookAtOverride’ı FOV açısı kadar sağa-sola sweep ile günceller (kafa/vücut bakışı). |
| **AmbientHandIK** | Bu modda sağ eli “Forehead Target” noktasına götürür (el alna). |

Hepsi aynı NPC GameObject’inde olmalı (BehaviorTreeRunner / blackboard ile aynı yerde).

---

## 3. Forehead Target (el alna hedefi)

- NPC’nin **child’ı** olarak **boş bir GameObject** oluştur (örn. adı: `HandIKTarget` veya `ForeheadTarget`).
- Bu objeyi **kafanın / alnın hizasına** taşı (elin gideceği nokta).
  - İstersen bunu head bone’un child’ı yapıp kemikle birlikte hareket etmesini sağlayabilirsin.
- **AmbientHandIK** component’inde **Forehead Target** alanına bu GameObject’i sürükle.

---

## 4. Özet checklist

- [ ] NPC’de: **BehaviorTreeRunner**, **NavAgentWrapper**, **Animator**, **LookAtIK** var.
- [ ] NPC’ye **AmbientLookController** eklendi.
- [ ] NPC’ye **AmbientLookSweepController** eklendi.
- [ ] NPC’ye **AmbientHandIK** eklendi.
- [ ] Başın yanında boş bir **Forehead Target** GameObject oluşturuldu.
- [ ] **AmbientHandIK** → **Forehead Target** alanına bu obje atandı.

Bu kadar. Sakin (düşük alertness) durumdayken NPC ara ara duracak, elini alna götürecek ve kafasını FOV kadar sağa-sola çevirecek.
