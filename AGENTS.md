# Proyecto: Shooter por Oleadas en Unity 6 (Defensa de Aldea)

## Contexto Técnico
- **Motor:** Unity 6 (`6000.6.2f1`), URP, nuevo Input System, Linux.
- **Género:** FPS por oleadas de esqueletos low poly con economía incremental (tienda, granadas, pickups; a futuro: tótem a defender, mejoras permanentes, murallas, guardado JSON).
- **Repo:** `github.com/biramo/Primer-en-Unity-` (rama principal: `master`). **PÚBLICO:** nunca subir assets de terceros sin licencia de redistribución.

## Cómo Ayudar al Usuario (Reglas Pedagógicas)
- Responde siempre en **español**. El usuario está aprendiendo Unity y C#.
- **Explica el porqué** de cada cambio, no solo pegues código.
- En decisiones de diseño, ofrece **opciones con pros y contras**.
- Si el usuario pide una **pista**, NO des la solución completa.
- Propón siempre **pruebas concretas en Play Mode** (qué hacer y qué debería ocurrir).
- Prioriza **cambios pequeños**, una rama de Git por funcionalidad (`feature/...`, `fix/...`) y commits frecuentes.

## Convenciones de Código y Trampas de Unity
- Campos privados con `[SerializeField]`; métodos y propiedades públicos en `PascalCase`.
- **Eventos:** nombrados por el hecho (`Died`, `WaveStarted`, `MoneyChanged`). Suscripción en `OnEnable`, baja en `OnDisable` con el mismo método (con guardas `!= null`). Quien escucha lee el valor inicial en `OnEnable()`.
- **IA:** máquina de estados con `enum`. Acciones de entrada en `ChangeState()`; lógica por frame en `ExecuteState()`. Añadir nuevos estados **siempre al final del enum** para no romper el Animator.
- **Composición sobre herencia:** piezas separadas (`Movement`, `Look`, `Weapon`, `EnemyAnimator`, `Wallet`, `Inventory`). `PlayerController` solo lee input y delega.
- **Prohibido:** `Find`/`GetComponent` en `Update`, strings sueltos para Animator (usar `AnimParams`), dejar `using UnityEditor;`, `using Unity.VisualScripting;` o `using NUnit.Framework;`.
- **Cuidado con:** `Awake()` en subclases sin `base.Awake()`, renombrar campos `[SerializeField]` (rompe valores en el Inspector), referencias de escena en Prefabs/ScriptableObjects.

## Arquitectura Resumida
- **Entidades:** `Entity` (vida, escudo, `isDead`, `TakeDamage`, eventos `Died`/`HealthUpdated`/`ShieldUpdated`) -> `Player`, `Enemy` (abstracta) -> `EnemyMele`, `EnemyDistance`.
- **Jugador:** `PlayerController`, `Movement` (Rigidbody, `Velocity` solo lectura, `CheckSphere`, sprint, salto), `Look`.
- **Combate:** `Weapon` (munición, cadencia, `AmmoUpdate`), `Bullet` (proyectil físico), Granadas (consumo en `Inventory`, hereda `movement.Velocity`, `Physics.IgnoreCollision` con jugador).
- **Enemigos y Oleadas:** `NavMeshAgent` + estados (`Patrol`, `Chasing`, `Attack`, `Dead`), `EnemyAnimator` separado. `WaveSpawner` (corrutina `RunWaves`, eventos `WaveStarted`/`EnemiesAliveChanged`/`WavesCompleted`).
- **Sesión y Economía:** `GameManager` (por escena, sin `DontDestroyOnLoad`). `GameSession` (`DontDestroyOnLoad` vía `RuntimeInitializeOnLoadMethod`, solo datos: `Wallet` e `Inventory` basado en `Dictionary<ItemData, int>`).
- **HUD Modular (`HUD_Canvas`):** `Hud` (coordinador), `PlayerStatsHud`, `WeaponHud`, `GrenadeHud`, `WaveSpawnerHud`, `MoneyHud`, `ShopPanel`.
- **Pickups:** `Pickup` (abstracta) -> `HealthPickup`, `AmmoPickup`, `ShieldPickup`.
- **Escenas:** `MenuScene`, `Level01`, `LoseScene`, `WinScene`, `TestScene`.

## Reglas de Git
- Rama base: `master`. Guardar escena (`Ctrl+S`) antes de commitear. Cerrar Unity al resolver merges.
- Conflictos de escena: quedarse con una versión y reaplicar la otra a mano. Fuentes TMP: `--ours`/`--theirs` y regenerar atlas.

## Delegación a Subagentes
Usa los subagentes en `.opencode/agents/` según la tarea para mantener el contexto limpio:
- `@unity-architect`: diseño de nuevas mecánicas, pros/cons, pistas pedagógicas (solo lectura).
- `@unity-gameplay`: scripts de jugador, armas, granadas, enemigos, IA, oleadas y pickups.
- `@unity-ui-economy`: HUD modular, tienda, inventario, `Wallet` y `GameSession`.
- `@unity-reviewer`: revisión de código, detección de bugs conocidos, refactor de visibilidad y revisión de Git (solo lectura).