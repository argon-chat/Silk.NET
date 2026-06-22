// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
using System.Text;
using Silk.NET.Core;
using Silk.NET.Core.Native;
using Silk.NET.Core.Attributes;
using Silk.NET.Core.Contexts;
using Silk.NET.Core.Loader;
using Silk.NET.WebGPU;
using Extension = Silk.NET.Core.Attributes.ExtensionAttribute;

#pragma warning disable 1591

namespace Silk.NET.WebGPU.Extensions.WGPU
{
    [Extension("wgpu.h")]
    public unsafe partial class Wgpu : NativeExtension<WebGPU>
    {
        public const string ExtensionName = "wgpu.h";
        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1263, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuGenerateReport")]
        public unsafe partial void GenerateReport(Instance* instance, GlobalReport* report);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1263, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuGenerateReport")]
        public unsafe partial void GenerateReport(Instance* instance, ref GlobalReport report);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1264, Column 12 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuInstanceEnumerateAdapters")]
        public unsafe partial nuint InstanceEnumerateAdapters(Instance* instance, [Flow(Silk.NET.Core.Native.FlowDirection.In)] InstanceEnumerateAdapterOptions* options, Adapter** adapters);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1264, Column 12 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuInstanceEnumerateAdapters")]
        public unsafe partial nuint InstanceEnumerateAdapters(Instance* instance, [Flow(Silk.NET.Core.Native.FlowDirection.In)] InstanceEnumerateAdapterOptions* options, ref Adapter* adapters);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1264, Column 12 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuInstanceEnumerateAdapters")]
        public unsafe partial nuint InstanceEnumerateAdapters(Instance* instance, [Flow(Silk.NET.Core.Native.FlowDirection.In)] ref readonly InstanceEnumerateAdapterOptions options, Adapter** adapters);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1264, Column 12 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuInstanceEnumerateAdapters")]
        public unsafe partial nuint InstanceEnumerateAdapters(Instance* instance, [Flow(Silk.NET.Core.Native.FlowDirection.In)] ref readonly InstanceEnumerateAdapterOptions options, ref Adapter* adapters);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1266, Column 25 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuQueueSubmitForIndex")]
        public unsafe partial ulong QueueSubmitForIndex(Queue* queue, nuint commandCount, CommandBuffer** commands);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1266, Column 25 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuQueueSubmitForIndex")]
        public unsafe partial ulong QueueSubmitForIndex(Queue* queue, nuint commandCount, ref CommandBuffer* commands);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1267, Column 11 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuQueueGetTimestampPeriod")]
        public unsafe partial float QueueGetTimestampPeriod(Queue* queue);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1270, Column 14 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuDevicePoll")]
        public unsafe partial Silk.NET.Core.Bool32 DevicePoll(Device* device, Silk.NET.Core.Bool32 wait, [Flow(Silk.NET.Core.Native.FlowDirection.In)] ulong* submissionIndex);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1270, Column 14 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuDevicePoll")]
        public unsafe partial Silk.NET.Core.Bool32 DevicePoll(Device* device, Silk.NET.Core.Bool32 wait, [Flow(Silk.NET.Core.Native.FlowDirection.In)] ref readonly ulong submissionIndex);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1271, Column 22 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuDeviceCreateShaderModuleSpirV")]
        public unsafe partial ShaderModule* DeviceCreateShaderModuleSpirV(Device* device, [Flow(Silk.NET.Core.Native.FlowDirection.In)] ShaderModuleDescriptorSpirV* descriptor);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1271, Column 22 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuDeviceCreateShaderModuleSpirV")]
        public unsafe partial ShaderModule* DeviceCreateShaderModuleSpirV(Device* device, [Flow(Silk.NET.Core.Native.FlowDirection.In)] ref readonly ShaderModuleDescriptorSpirV descriptor);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1273, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuSetLogCallback")]
        public unsafe partial void SetLogCallback(PfnLogCallback callback, void* userdata);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1273, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuSetLogCallback")]
        public partial void SetLogCallback<T0>(PfnLogCallback callback, ref T0 userdata) where T0 : unmanaged;

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1275, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuSetLogLevel")]
        public partial void SetLogLevel(LogLevel level);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1277, Column 14 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuGetVersion")]
        public partial uint GetVersion();

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1286, Column 11 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuDeviceGetNativeMetalDevice")]
        public unsafe partial void* DeviceGetNativeMetalDevice(Device* device);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1295, Column 11 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuQueueGetNativeMetalCommandQueue")]
        public unsafe partial void* QueueGetNativeMetalCommandQueue(Queue* queue);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1304, Column 11 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuTextureGetNativeMetalTexture")]
        public unsafe partial void* TextureGetNativeMetalTexture(Texture* texture);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1306, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuRenderPassEncoderSetImmediates")]
        public unsafe partial void RenderPassEncoderSetImmediates(RenderPassEncoder* encoder, uint offset, uint sizeBytes, [Flow(Silk.NET.Core.Native.FlowDirection.In)] void* data);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1306, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuRenderPassEncoderSetImmediates")]
        public unsafe partial void RenderPassEncoderSetImmediates<T0>(RenderPassEncoder* encoder, uint offset, uint sizeBytes, [Flow(Silk.NET.Core.Native.FlowDirection.In)] ref readonly T0 data) where T0 : unmanaged;

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1307, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuComputePassEncoderSetImmediates")]
        public unsafe partial void ComputePassEncoderSetImmediates(ComputePassEncoder* encoder, uint offset, uint sizeBytes, [Flow(Silk.NET.Core.Native.FlowDirection.In)] void* data);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1307, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuComputePassEncoderSetImmediates")]
        public unsafe partial void ComputePassEncoderSetImmediates<T0>(ComputePassEncoder* encoder, uint offset, uint sizeBytes, [Flow(Silk.NET.Core.Native.FlowDirection.In)] ref readonly T0 data) where T0 : unmanaged;

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1308, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuRenderBundleEncoderSetImmediates")]
        public unsafe partial void RenderBundleEncoderSetImmediates(RenderBundleEncoder* encoder, uint offset, uint sizeBytes, [Flow(Silk.NET.Core.Native.FlowDirection.In)] void* data);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1308, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuRenderBundleEncoderSetImmediates")]
        public unsafe partial void RenderBundleEncoderSetImmediates<T0>(RenderBundleEncoder* encoder, uint offset, uint sizeBytes, [Flow(Silk.NET.Core.Native.FlowDirection.In)] ref readonly T0 data) where T0 : unmanaged;

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1310, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuRenderPassEncoderMultiDrawIndirect")]
        public unsafe partial void RenderPassEncoderMultiDrawIndirect(RenderPassEncoder* encoder, Buffer* buffer, ulong offset, uint count);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1311, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuRenderPassEncoderMultiDrawIndexedIndirect")]
        public unsafe partial void RenderPassEncoderMultiDrawIndexedIndirect(RenderPassEncoder* encoder, Buffer* buffer, ulong offset, uint count);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1313, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuRenderPassEncoderMultiDrawIndirectCount")]
        public unsafe partial void RenderPassEncoderMultiDrawIndirectCount(RenderPassEncoder* encoder, Buffer* buffer, ulong offset, Buffer* count_buffer, ulong count_buffer_offset, uint max_count);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1314, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuRenderPassEncoderMultiDrawIndexedIndirectCount")]
        public unsafe partial void RenderPassEncoderMultiDrawIndexedIndirectCount(RenderPassEncoder* encoder, Buffer* buffer, ulong offset, Buffer* count_buffer, ulong count_buffer_offset, uint max_count);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1316, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuComputePassEncoderBeginPipelineStatisticsQuery")]
        public unsafe partial void ComputePassEncoderBeginPipelineStatisticsQuery(ComputePassEncoder* computePassEncoder, QuerySet* querySet, uint queryIndex);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1317, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuComputePassEncoderEndPipelineStatisticsQuery")]
        public unsafe partial void ComputePassEncoderEndPipelineStatisticsQuery(ComputePassEncoder* computePassEncoder);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1318, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuRenderPassEncoderBeginPipelineStatisticsQuery")]
        public unsafe partial void RenderPassEncoderBeginPipelineStatisticsQuery(RenderPassEncoder* renderPassEncoder, QuerySet* querySet, uint queryIndex);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1319, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuRenderPassEncoderEndPipelineStatisticsQuery")]
        public unsafe partial void RenderPassEncoderEndPipelineStatisticsQuery(RenderPassEncoder* renderPassEncoder);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1321, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuComputePassEncoderWriteTimestamp")]
        public unsafe partial void ComputePassEncoderWriteTimestamp(ComputePassEncoder* computePassEncoder, QuerySet* querySet, uint queryIndex);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1322, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuRenderPassEncoderWriteTimestamp")]
        public unsafe partial void RenderPassEncoderWriteTimestamp(RenderPassEncoder* renderPassEncoder, QuerySet* querySet, uint queryIndex);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1325, Column 14 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuDeviceStartGraphicsDebuggerCapture")]
        public unsafe partial Silk.NET.Core.Bool32 DeviceStartGraphicsDebuggerCapture(Device* device);

        /// <summary>To be documented.</summary>
        [NativeName("Src", "Line 1326, Column 10 in wgpu.h")]
        [NativeApi(EntryPoint = "wgpuDeviceStopGraphicsDebuggerCapture")]
        public unsafe partial void DeviceStopGraphicsDebuggerCapture(Device* device);

        public Wgpu(INativeContext ctx)
            : base(ctx)
        {
        }
    }
}

