// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.


using System;
using Silk.NET.Core.Attributes;

#pragma warning disable 1591

namespace Silk.NET.WebGPU.Extensions.WGPU
{
    [Flags]
    [NativeName("Name", "WGPUInstanceFlag")]
    public enum InstanceFlag : long
    {
        [NativeName("Name", "WGPUInstanceFlag_Empty")]
        Empty = 0x0,
        [NativeName("Name", "WGPUInstanceFlag_Debug")]
        Debug = 0x1,
        [NativeName("Name", "WGPUInstanceFlag_Validation")]
        Validation = 0x2,
        [NativeName("Name", "WGPUInstanceFlag_DiscardHalLabels")]
        DiscardHalLabels = 0x4,
        [NativeName("Name", "WGPUInstanceFlag_AllowUnderlyingNoncompliantAdapter")]
        AllowUnderlyingNoncompliantAdapter = 0x8,
        [NativeName("Name", "WGPUInstanceFlag_GPUBasedValidation")]
        GpuBasedValidation = 0x10,
        [NativeName("Name", "WGPUInstanceFlag_ValidationIndirectCall")]
        ValidationIndirectCall = 0x20,
        [NativeName("Name", "WGPUInstanceFlag_AutomaticTimestampNormalization")]
        AutomaticTimestampNormalization = 0x40,
        [NativeName("Name", "WGPUInstanceFlag_Default")]
        Default = 0x1000000,
        [NativeName("Name", "WGPUInstanceFlag_Debugging")]
        Debugging = 0x2000000,
        [NativeName("Name", "WGPUInstanceFlag_AdvancedDebugging")]
        AdvancedDebugging = 0x4000000,
        [NativeName("Name", "WGPUInstanceFlag_WithEnv")]
        WithEnv = 0x8000000,
        [NativeName("Name", "WGPUInstanceFlag_Force32")]
        Force32 = 0x7FFFFFFF,
    }
}
