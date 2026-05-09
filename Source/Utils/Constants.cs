using Unity.Profiling;

namespace UImGui
{
	public static class Constants
	{
		public static readonly uint Version = (3 << 16) | (2 << 8) | (4);

		public static readonly string UImGuiCommandBuffer = "UImGui";

		// TODO: Test all profile markers.
		public static readonly ProfilerMarker PrepareFrameMarker = new ProfilerMarker("UImGui.PrepareFrame");
		public static readonly ProfilerMarker LayoutMarker = new ProfilerMarker("UImGui.Layout");
		public static readonly ProfilerMarker DrawListMarker = new ProfilerMarker("UImGui.RenderDrawLists");

		public static readonly ProfilerMarker UpdateMeshMarker = new ProfilerMarker("UImGui.RendererMesh.UpdateMesh");
		public static readonly ProfilerMarker CreateDrawCommandsMarker = new ProfilerMarker("UImGui.RendererMesh.CreateDrawCommands");

		public static readonly ProfilerMarker UpdateBuffersMarker = new ProfilerMarker("UImGui.RendererProcedural.UpdateBuffers");
		public static readonly ProfilerMarker CreateDrawComandsMarker = new ProfilerMarker("UImGui.RendererProcedural.CreateDrawCommands");

		public static readonly string ExecuteDrawCommandsMarker = "UImGui.ExecuteDrawCommands";
	}
}