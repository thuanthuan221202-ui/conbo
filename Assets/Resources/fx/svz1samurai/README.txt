SvZ1 Samurai auras

Imported from Samurai-Vs-Zombies-1.2Remastered (Unity 2017.4.40f1).

Prefabs:
  SamuraiSilver.prefab
  SamuraiPurple.prefab
  SamuraiGold.prefab
  WarriorRed.prefab

The materials/ and textures/ folders contain the original SvZ1 burst
materials, PNGs, and texture import settings. The original built-in shader
reference is preserved. Separate copies retain SvZ1's import settings;
SvZ2's existing burst textures have different settings.

The three original prefabs retain the legacy EllipsoidParticleEmitter,
ParticleAnimator, ParticleRenderer, and five-second PreloadParticles
settings. They use SvZ2's existing PreloadParticles and PrefabLink scripts.
Only the empty Missing Script component was removed, the root position
was reset to zero for convenient placement, and PrefabLink paths were
updated to this folder.

WarriorRed uses the original purple_burst material and texture. Its red
appearance comes from its distinct ParticleAnimator color sequence, which
is preserved exactly. It remains at the original SvZ1 particle scale and
is not assigned to a character.

HSamuraiSilver automatically receives SamuraiSilverSvZ2 through
AutoPaperdollAdapter. Its dedicated svz1_silver_aura attachment uses the
model root, a (0, 0.5, 0) local position, and unit local scale.
SamuraiSilverSvZ2.prefab uses the original silver material and texture,
with particle size set to 3.2-4.8 and size growth to 0.032, four times the
initial SvZ2 conversion for better coverage. Particle energy (lifetime)
is 4.5-6 seconds for a softer aura. Prewarm is 8 seconds
so the longer-lived aura is already filled when the character spawns.
The existing body_effect joint is preserved. This assignment applies
to HSamuraiSilver and HSamuraiSilverBoss in every locale. Both use the same
silver prefab, position, particle size, growth, energy, and prewarm settings.

SamuraiSpearBig automatically receives SamuraiPurpleSvZ2 through the same
attachment path. It uses the existing body_effect transform as its parent,
with a (-0.15, 0.5, 0) local position. Its particle size (3.2-4.8), size growth
(0.032), energy (4.5-6 seconds), and prewarm (8 seconds) match the tuned
HSamuraiSilver aura. The normal SamuraiSpear is unaffected.

HSamuraiBig and HSamuraiBig_Zombie_Boss automatically receive SamuraiGoldSvZ2
on the model root at local position (0, 0.5, 0). They use the same tuned
HSamuraiSilver particle size (3.2-4.8), size growth (0.032), energy
(4.5-6 seconds), and prewarm (8 seconds). HSamuraiBigZombie is unaffected.

FemaleWarriorBig automatically receives WarriorRedSvZ2 through its existing
body_effect transform at local position (0, 0.5, 0). It uses the tuned
HSamuraiSilver values: particle size 3.2-4.8, size growth 0.032, energy
4.5-6 seconds, and prewarm 8 seconds. Normal FemaleWarrior and
FemaleWarriorZombie are unaffected.

FarmerBig, FarmerBig_Boss, and FarmerBig_ZombieBoss receive SamuraiPurpleSvZ2,
and NobunagaBig receives WarriorRedSvZ2. They attach through their existing
body_effect transform at local position (0, 0.5, 0) and use the same tuned
HSamuraiSilver values: particle size 3.2-4.8, size growth 0.032, energy
4.5-6 seconds, and prewarm 8 seconds. Farmer, FarmerBigZombie, Nobunaga,
and NobunagaZombie are unaffected.

NobunagaBig_Boss, TakedaZombie_Boss, and BlindSwordsman_ZMBig receive
SamuraiPurpleSvZ2 at local position (0, 0.5, 0), with the same HSamuraiSilver
settings listed above. Takeda and Blind Swordsman use their body_effect
transform; Nobunaga uses the model-root fallback because its Nobunaga joint
table has no body_effect entry. These assignments match the actual Character
record IDs because their internal IDs are shared with other variants.
NobunagaBig keeps its red aura, and BlindSwordsmanBig keeps its blue aura.

SamuraiArcherVillage receives SamuraiPurpleSvZ2 through its body_effect
transform at local position (0, 0.5, 0). Its internal id is Takeda, so the
attachment matches the SamuraiArcherVillage record specifically.

BlindSwordsmanBig receives the new SamuraiBlueSvZ2 aura at local position
(0, 0.5, 0). It uses blue_burst.png through blue_burst.mat, the neutral
silver color sequence, and the same tuned size, growth, energy, and prewarm
as HSamuraiSilver. Normal BlindSwordsman is unaffected.

CrawlingTorso_Charm receives SamuraiPurpleSvZ2, Oni_Charm receives
SamuraiBlueOniSvZ2 through its Oni_Blue Character record, and
UndeadShogun_Charm receives SamuraiGoldUndeadShogunSvZ2. All three attach
through their body_effect transform at local position (0, 0.5, 0). Oni's
dedicated prefab uses the same blue_burst material and settings as
SamuraiBlueSvZ2, but its BlueMain child has local position (0.18, 0.45, 0).
Undead Shogun's dedicated prefab uses the same gold material and settings as
SamuraiGoldSvZ2, but its GoldMain child has local position (0.07, -0.13, 0).

Attaching to a character
-----------------------
Use the prefab, rather than just its material, to retain the animated aura.
AutoPaperdoll can spawn it through a joint's autoAttachPrefab field.
For characters constructed from data bundles, the equivalent field is
JointSchema.prefab, which AutoPaperdollAdapter assigns at runtime.

The SvZ1 setup uses a body_effect joint with a (0, 50, 0) position offset
and zero rotation and scale offsets. These are SvZ1 model units, not a
universal offset for SvZ2 skeletons. Existing SvZ2 body_effect joints may
already be positioned at the character's torso.

Original particle sizes are 80-120 units. Unity 2017's legacy particle
billboards do not inherit Transform scale (verified by rendering at two
attachment scales). Use SamuraiSilverSvZ2 for the converted silver aura.
For other colors, duplicate the original prefab and multiply minSize,
maxSize, and ParticleAnimator.sizeGrow by 0.01. Preserve the material,
color animation, emission, lifetime, rotation, and prewarm settings.

Example runtime attachment with the existing AutoPaperdoll API:

  GameObject prefab = Resources.Load<GameObject>(
      "fx/SvZ1Samurai/SamuraiSilverSvZ2");
  GameObject aura = paperdoll.InstantiateObjectOnJoint(
      prefab, "body_effect", true, true);

The original SamuraiSilver, SamuraiPurple, and SamuraiGold resource paths
still refer to the SvZ1-sized prefabs. The particles simulate in local
space and follow the attachment; PreloadParticles makes the aura visible
immediately.

All imported burst prefabs enable PreloadParticles.restartEmissionOnAwake.
Character death disables legacy child emitters during the melt effect, while
pooled character instances retain those emitters. On reuse, PreloadParticles
clears the stopped particles, restores Emit, and prewarms the aura again.
