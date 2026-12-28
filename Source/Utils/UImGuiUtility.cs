using ImGuiNET;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UImGui.Renderer;
using UImGui.Texture;
using UImGui.VR;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UTexture = UnityEngine.Texture;

namespace UImGui
{
	public static class UImGuiUtility
	{
		public static readonly HashSet<UImGui> Instances = new();
		public static IntPtr GetTextureId(UTexture texture) => Context?.TextureManager.GetTextureId(texture) ?? IntPtr.Zero;
		public static SpriteInfo GetSpriteInfo(Sprite sprite) => Context?.TextureManager.GetSpriteInfo(sprite) ?? null;

		public static Context Context;
		public static VRContext VRContext;

		#region Events
		
		public static event Action<UImGui> Layout;
		public static event Action<UImGui> OnInitialize;
		public static event Action<UImGui> OnDeinitialize;
		public static void DoLayout(UImGui uimgui) => Layout?.Invoke(uimgui);
		public static void DoOnInitialize(UImGui uimgui) => OnInitialize?.Invoke(uimgui);
		public static void DoOnDeinitialize(UImGui uimgui) => OnDeinitialize?.Invoke(uimgui);
		#endregion

		public static unsafe Context CreateContext()
		{
			return new Context
			{
				ImGuiContext = ImGui.CreateContext(),
/*#if !UIMGUI_REMOVE_IMPLOT
				ImPlotContext = ImPlotNET.ImPlot.CreateContext(),
#endif
#if !UIMGUI_REMOVE_IMNODES
				ImNodesContext = new IntPtr(imnodesNET.imnodes.CreateContext()),
#endif*/
				TextureManager = new TextureManager(),
				DrawCommands = new List<DrawCommand>(32)
			};
		}
		
		public static VRContext CreateVRContext(VRConfiguration configuration)
		{
			return new VRContext
			{
				VirtualXRInput = new VirtualXRInput(configuration.vrInputAsset, configuration.handCursorMode),
				WorldSpaceTransformer = new WorldSpaceTransformer(configuration.worldSpaceConfig),
				VRManipulator = configuration.vrManipulator,
			};
		}

		public static void DestroyContext(Context context)
		{
			ImGui.DestroyContext(context.ImGuiContext);

/*#if !UIMGUI_REMOVE_IMPLOT
			ImPlotNET.ImPlot.DestroyContext(context.ImPlotContext);
#endif
#if !UIMGUI_REMOVE_IMNODES
			imnodesNET.imnodes.DestroyContext(context.ImNodesContext);
#endif*/
		}

		public static void SetCurrentContext(Context context, VRContext vrContext)
		{
			Context = context;
			ImGui.SetCurrentContext(context?.ImGuiContext ?? IntPtr.Zero);

/*#if !UIMGUI_REMOVE_IMPLOT
			ImPlotNET.ImPlot.SetImGuiContext(context?.ImGuiContext ?? IntPtr.Zero);
#endif
#if !UIMGUI_REMOVE_IMGUIZMO
			ImGuizmoNET.ImGuizmo.SetImGuiContext(context?.ImGuiContext ?? IntPtr.Zero);
#endif
#if !UIMGUI_REMOVE_IMNODES
			imnodesNET.imnodes.SetImGuiContext(context?.ImGuiContext ?? IntPtr.Zero);
#endif*/

			VRContext = vrContext;
		}
		
		public static void ResetStaticContext()
		{
			Context = null;
			VRContext = null;

			Layout = null;
			OnInitialize = null;
			OnDeinitialize = null;
		}
	}
}