using UnityEngine;
#if !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

// Teclado e mouse. Funciona com o sistema de entrada antigo e com o novo da Unity.
static class Entrada
{
#if ENABLE_LEGACY_INPUT_MANAGER
    static float Eixo(KeyCode menos, KeyCode mais) { return (Input.GetKey(mais) ? 1f : 0f) - (Input.GetKey(menos) ? 1f : 0f); }
    public static Vector2 Andar { get { return new Vector2(Eixo(KeyCode.A, KeyCode.D), Eixo(KeyCode.S, KeyCode.W)); } }
    public static Vector2 Olhar { get { return new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")); } }
    public static bool Atirar { get { return Input.GetMouseButtonDown(0); } }
    public static bool Mirar { get { return Input.GetMouseButton(1); } }
    public static bool Correr { get { return Input.GetKey(KeyCode.LeftShift); } }
    public static bool Pular { get { return Input.GetKeyDown(KeyCode.Space); } }
    public static bool Usar { get { return Input.GetKeyDown(KeyCode.E); } }
    public static bool Reiniciar { get { return Input.GetKeyDown(KeyCode.R); } }
    public static bool Pausar { get { return Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P); } }
    public static int Fase { get { return Input.GetKeyDown(KeyCode.Alpha1) ? 1 : Input.GetKeyDown(KeyCode.Alpha2) ? 2 : 0; } }
#else
    static Keyboard T { get { return Keyboard.current; } }
    static Mouse M { get { return Mouse.current; } }
    static float Eixo(Key menos, Key mais) { return T == null ? 0f : (T[mais].isPressed ? 1f : 0f) - (T[menos].isPressed ? 1f : 0f); }
    static bool Apertou(Key k) { return T != null && T[k].wasPressedThisFrame; }
    public static Vector2 Andar { get { return new Vector2(Eixo(Key.A, Key.D), Eixo(Key.S, Key.W)); } }
    public static Vector2 Olhar { get { return M == null ? Vector2.zero : M.delta.ReadValue() * 0.05f; } }
    public static bool Atirar { get { return M != null && M.leftButton.wasPressedThisFrame; } }
    public static bool Mirar { get { return M != null && M.rightButton.isPressed; } }
    public static bool Correr { get { return T != null && T[Key.LeftShift].isPressed; } }
    public static bool Pular { get { return Apertou(Key.Space); } }
    public static bool Usar { get { return Apertou(Key.E); } }
    public static bool Reiniciar { get { return Apertou(Key.R); } }
    public static bool Pausar { get { return Apertou(Key.Escape) || Apertou(Key.P); } }
    public static int Fase { get { return Apertou(Key.Digit1) ? 1 : Apertou(Key.Digit2) ? 2 : 0; } }
#endif
}
