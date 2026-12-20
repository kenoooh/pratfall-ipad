public static class PerformanceMonitorTypes
{
	public static readonly PerformanceMonitorType[] All = CreateAll();

	private static PerformanceMonitorType[] CreateAll()
	{
		return new PerformanceMonitorType[61]
		{
			PerformanceMonitorType.TimeFps,
			PerformanceMonitorType.TimeProcess,
			PerformanceMonitorType.TimePhysicsProcess,
			PerformanceMonitorType.TimeNavigationProcess,
			PerformanceMonitorType.MemoryStatic,
			PerformanceMonitorType.MemoryStaticMax,
			PerformanceMonitorType.MemoryMessageBufferMax,
			PerformanceMonitorType.ObjectCount,
			PerformanceMonitorType.ObjectResourceCount,
			PerformanceMonitorType.ObjectNodeCount,
			PerformanceMonitorType.ObjectOrphanNodeCount,
			PerformanceMonitorType.RenderTotalObjectsInFrame,
			PerformanceMonitorType.RenderTotalPrimitivesInFrame,
			PerformanceMonitorType.RenderTotalDrawCallsInFrame,
			PerformanceMonitorType.RenderVideoMemUsed,
			PerformanceMonitorType.RenderTextureMemUsed,
			PerformanceMonitorType.RenderBufferMemUsed,
			PerformanceMonitorType.Physics2DActiveObjects,
			PerformanceMonitorType.Physics2DCollisionPairs,
			PerformanceMonitorType.Physics2DIslandCount,
			PerformanceMonitorType.Physics3DActiveObjects,
			PerformanceMonitorType.Physics3DCollisionPairs,
			PerformanceMonitorType.Physics3DIslandCount,
			PerformanceMonitorType.AudioOutputLatency,
			PerformanceMonitorType.NavigationActiveMaps,
			PerformanceMonitorType.NavigationRegionCount,
			PerformanceMonitorType.NavigationAgentCount,
			PerformanceMonitorType.NavigationLinkCount,
			PerformanceMonitorType.NavigationPolygonCount,
			PerformanceMonitorType.NavigationEdgeCount,
			PerformanceMonitorType.NavigationEdgeMergeCount,
			PerformanceMonitorType.NavigationEdgeConnectionCount,
			PerformanceMonitorType.NavigationEdgeFreeCount,
			PerformanceMonitorType.NavigationObstacleCount,
			PerformanceMonitorType.PipelineCompilationsCanvas,
			PerformanceMonitorType.PipelineCompilationsMesh,
			PerformanceMonitorType.PipelineCompilationsSurface,
			PerformanceMonitorType.PipelineCompilationsDraw,
			PerformanceMonitorType.PipelineCompilationsSpecialization,
			PerformanceMonitorType.Navigation2DActiveMaps,
			PerformanceMonitorType.Navigation2DRegionCount,
			PerformanceMonitorType.Navigation2DAgentCount,
			PerformanceMonitorType.Navigation2DLinkCount,
			PerformanceMonitorType.Navigation2DPolygonCount,
			PerformanceMonitorType.Navigation2DEdgeCount,
			PerformanceMonitorType.Navigation2DEdgeMergeCount,
			PerformanceMonitorType.Navigation2DEdgeConnectionCount,
			PerformanceMonitorType.Navigation2DEdgeFreeCount,
			PerformanceMonitorType.Navigation2DObstacleCount,
			PerformanceMonitorType.Navigation3DActiveMaps,
			PerformanceMonitorType.Navigation3DRegionCount,
			PerformanceMonitorType.Navigation3DAgentCount,
			PerformanceMonitorType.Navigation3DLinkCount,
			PerformanceMonitorType.Navigation3DPolygonCount,
			PerformanceMonitorType.Navigation3DEdgeCount,
			PerformanceMonitorType.Navigation3DEdgeMergeCount,
			PerformanceMonitorType.Navigation3DEdgeConnectionCount,
			PerformanceMonitorType.Navigation3DEdgeFreeCount,
			PerformanceMonitorType.Navigation3DObstacleCount,
			PerformanceMonitorType.QuadHeadTotalAllocatedBytes,
			PerformanceMonitorType.QuadHeadGcTiming
		};
	}

	public static string GetName(PerformanceMonitorType type)
	{
		if ((ulong)type <= 58uL)
		{
			switch ((int)type)
			{
			case 0:
				return "TimeFps";
			case 1:
				return "TimeProcess";
			case 2:
				return "TimePhysicsProcess";
			case 3:
				return "TimeNavigationProcess";
			case 4:
				return "MemoryStatic";
			case 5:
				return "MemoryStaticMax";
			case 6:
				return "MemoryMessageBufferMax";
			case 7:
				return "ObjectCount";
			case 8:
				return "ObjectResourceCount";
			case 9:
				return "ObjectNodeCount";
			case 10:
				return "ObjectOrphanNodeCount";
			case 11:
				return "RenderTotalObjectsInFrame";
			case 12:
				return "RenderTotalPrimitivesInFrame";
			case 13:
				return "RenderTotalDrawCallsInFrame";
			case 14:
				return "RenderVideoMemUsed";
			case 15:
				return "RenderTextureMemUsed";
			case 16:
				return "RenderBufferMemUsed";
			case 17:
				return "Physics2DActiveObjects";
			case 18:
				return "Physics2DCollisionPairs";
			case 19:
				return "Physics2DIslandCount";
			case 20:
				return "Physics3DActiveObjects";
			case 21:
				return "Physics3DCollisionPairs";
			case 22:
				return "Physics3DIslandCount";
			case 23:
				return "AudioOutputLatency";
			case 24:
				return "NavigationActiveMaps";
			case 25:
				return "NavigationRegionCount";
			case 26:
				return "NavigationAgentCount";
			case 27:
				return "NavigationLinkCount";
			case 28:
				return "NavigationPolygonCount";
			case 29:
				return "NavigationEdgeCount";
			case 30:
				return "NavigationEdgeMergeCount";
			case 31:
				return "NavigationEdgeConnectionCount";
			case 32:
				return "NavigationEdgeFreeCount";
			case 33:
				return "NavigationObstacleCount";
			case 34:
				return "PipelineCompilationsCanvas";
			case 35:
				return "PipelineCompilationsMesh";
			case 36:
				return "PipelineCompilationsSurface";
			case 37:
				return "PipelineCompilationsDraw";
			case 38:
				return "PipelineCompilationsSpecialization";
			case 39:
				return "Navigation2DActiveMaps";
			case 40:
				return "Navigation2DRegionCount";
			case 41:
				return "Navigation2DAgentCount";
			case 42:
				return "Navigation2DLinkCount";
			case 43:
				return "Navigation2DPolygonCount";
			case 44:
				return "Navigation2DEdgeCount";
			case 45:
				return "Navigation2DEdgeMergeCount";
			case 46:
				return "Navigation2DEdgeConnectionCount";
			case 47:
				return "Navigation2DEdgeFreeCount";
			case 48:
				return "Navigation2DObstacleCount";
			case 49:
				return "Navigation3DActiveMaps";
			case 50:
				return "Navigation3DRegionCount";
			case 51:
				return "Navigation3DAgentCount";
			case 52:
				return "Navigation3DLinkCount";
			case 53:
				return "Navigation3DPolygonCount";
			case 54:
				return "Navigation3DEdgeCount";
			case 55:
				return "Navigation3DEdgeMergeCount";
			case 56:
				return "Navigation3DEdgeConnectionCount";
			case 57:
				return "Navigation3DEdgeFreeCount";
			case 58:
				return "Navigation3DObstacleCount";
			}
		}
		switch (type)
		{
		case PerformanceMonitorType.QuadHeadTotalAllocatedBytes:
			return "QuadHeadTotalAllocatedBytes";
		case PerformanceMonitorType.QuadHeadGcTiming:
			return "QuadHeadGcTiming";
		default:
		{
			long num = (long)type;
			return num.ToString();
		}
		}
	}
}
