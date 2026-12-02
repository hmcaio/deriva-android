// SPDX-License-Identifier: GPL-3.0-or-later
#ifndef DERIVA_FOG_INCLUDED
#define DERIVA_FOG_INCLUDED

// The 2014 curve, computed per vertex: e^(-distance * density). The scenes are set to exp2,
// which the 2014 shaders never read. unity_FogParams.y is density / ln 2 in every fog mode.
// Returns 1 for unfogged and 0 for fully fogged.
half DerivaFog(float3 positionWS)
{
    float density = unity_FogParams.y * 0.69314718;
    return saturate(exp(-length(TransformWorldToView(positionWS)) * density));
}

#endif
