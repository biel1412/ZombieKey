// Relevo tirado da propria imagem: as partes claras ficam altas e as escuras, fundas.
// Nao depende das tangentes da malha, que as pecas feitas por codigo nao tem.
#ifndef ZOMBIEKEY_RELEVO
#define ZOMBIEKEY_RELEVO

// Claridade como o olho ve, igual nos dois modos de cor da Unity
half Vista(half x)
{
    #ifdef UNITY_COLORSPACE_GAMMA
    return x;
    #else
    return sqrt(max(x, 0));
    #endif
}

half Altura(half3 c) { return Vista(dot(c, half3(0.3, 0.59, 0.11))); }

// Um eixo qualquer, so para a Unity conseguir passar a normal para a luz
void EixoDaMalha(inout appdata_full v)
{
    float3 eixo = abs(v.normal.y) > 0.9 ? float3(1, 0, 0) : float3(0, 1, 0);
    v.tangent = float4(normalize(cross(v.normal, eixo)), 1);
}

// h, hx e hy: altura em metros neste ponto, no pixel do lado e no de cima
float3 Inclinar(float3 normal, float3 pos, float h, float hx, float hy)
{
    float3 dx = ddx(pos), dy = ddy(pos);
    float3 rx = cross(dy, normal), ry = cross(normal, dx);
    float det = dot(dx, rx);
    float3 desvio = (det < 0 ? -1 : 1) * ((hx - h) * rx + (hy - h) * ry);
    return normalize(max(abs(det), 1e-9) * normal - desvio);
}
#endif
