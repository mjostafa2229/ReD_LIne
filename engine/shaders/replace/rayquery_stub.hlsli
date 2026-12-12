#ifndef LARP_RAYQUERY_STUB_INCLUDED
#define LARP_RAYQUERY_STUB_INCLUDED

// For devices below ray-tracing tier 1.1 (GTX 16 series): with LARP_NO_RAY_QUERY every inline ray query becomes one that
// hits nothing, so the pass still runs (it was dropped before) at no ray-tracing cost. Without the define this file adds
// nothing and the compiled shader is unchanged.
#ifdef LARP_NO_RAY_QUERY
template<uint Flags> struct LarpNoHitQuery
{
    void TraceRayInline(RaytracingAccelerationStructure scene, uint flags, uint mask, RayDesc ray) {}
    bool Proceed() { return false; }
    void Abort() {}
    void CommitNonOpaqueTriangleHit() {}
    void CommitProceduralPrimitiveHit(float t) {}
    uint CommittedStatus() { return COMMITTED_NOTHING; }
    uint CandidateType() { return CANDIDATE_NON_OPAQUE_TRIANGLE; }
    float CommittedRayT() { return 0; }
    float CandidateTriangleRayT() { return 0; }
    uint CommittedGeometryIndex() { return 0; }
    uint CommittedPrimitiveIndex() { return 0; }
    uint CommittedInstanceIndex() { return 0; }
    uint CommittedInstanceID() { return 0; }
    uint CommittedInstanceContributionToHitGroupIndex() { return 0; }
    float2 CommittedTriangleBarycentrics() { return float2(0, 0); }
    bool CommittedTriangleFrontFace() { return false; }
    uint CandidateGeometryIndex() { return 0; }
    uint CandidatePrimitiveIndex() { return 0; }
    uint CandidateInstanceIndex() { return 0; }
    uint CandidateInstanceID() { return 0; }
    uint CandidateInstanceContributionToHitGroupIndex() { return 0; }
    float2 CandidateTriangleBarycentrics() { return float2(0, 0); }
    bool CandidateTriangleFrontFace() { return false; }
    float3x4 CommittedObjectToWorld3x4() { return (float3x4)0; }
    float4x3 CommittedObjectToWorld4x3() { return (float4x3)0; }
    float3x4 CommittedWorldToObject3x4() { return (float3x4)0; }
    float4x3 CommittedWorldToObject4x3() { return (float4x3)0; }
    float3x4 CandidateObjectToWorld3x4() { return (float3x4)0; }
    float4x3 CandidateObjectToWorld4x3() { return (float4x3)0; }
    float3x4 CandidateWorldToObject3x4() { return (float3x4)0; }
    float4x3 CandidateWorldToObject4x3() { return (float4x3)0; }
    float3 CommittedObjectRayOrigin() { return float3(0, 0, 0); }
    float3 CommittedObjectRayDirection() { return float3(0, 0, 0); }
    float3 CandidateObjectRayOrigin() { return float3(0, 0, 0); }
    float3 CandidateObjectRayDirection() { return float3(0, 0, 0); }
};
#define RayQuery LarpNoHitQuery
#endif

#endif
