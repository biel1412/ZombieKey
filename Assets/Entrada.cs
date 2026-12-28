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
    public static bool Apagar { get { return Input.GetKeyDown(KeyCode.Backspace); } }
    // Posicao do mouse contando de cima, como nos paineis da tela
    public static Vector2 Mouse { get { return new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y); } }
    static bool Numero(int n) { return Input.GetKeyDown(KeyCode.Alpha0 + n) || Input.GetKeyDown(KeyCode.Keypad0 + n); }
#else
    static Keyboard T { get { return Keyboard.current; } }
    static UnityEngine.InputSystem.Mouse M { get { return UnityEngine.InputSystem.Mouse.current; } }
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
    public static bool Apagar { get { return Apertou(Key.Backspace); } }
    public static Vector2 Mouse
    {
        get
        {
            Vector2 p = M == null ? Vector2.zero : M.position.ReadValue();
            return new Vector2(p.x, Screen.height - p.y);
        }
    }
    // No teclado novo, o 0 vem depois do 9
    static bool Numero(int n) { return Apertou(n == 0 ? Key.Digit0 : Key.Digit1 + (n - 1)) || Apertou(Key.Numpad0 + n); }
#endif

    // Numero apertado agora, ou -1
    public static int Digito
    {
        get
        {
            for (int n = 0; n < 10; n++) if (Numero(n)) return n;
            return -1;
        }
    }
    public static int Fase { get { return Mathf.Max(0, Digito); } }
    public static int Arma { get { return Digito; } }
}
