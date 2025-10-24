
using System;
using UnityEngine;

namespace Knit.Volume
{
	[RequireComponent( typeof( SkinnedMeshRenderer))]
	public sealed class VolumeBlendShape : VolumeElement
	{
		internal bool Initialize()
		{
			if( m_Renderer == null)
			{
				m_Renderer = GetComponent<SkinnedMeshRenderer>();
			}
			return m_Renderer != null && m_Target >= 0;
		}
		internal void OnDisable()
		{
			m_Renderer = null;
		}
		protected internal override void Evaluate( float t)
		{
			if( Initialize() != false)
			{
				m_Renderer.SetBlendShapeWeight( m_Target, 
					Mathf.Clamp( m_Value.Evaluate( t) * 100.0f, 0, 100));
			}
		}
	#if UNITY_EDITOR
		protected internal override int PropertyOrder
		{
			get{ return 10; }
		}
	#endif
		[SerializeField, BlendShapeTarget]
		int m_Target = -1;
		[SerializeField]
		AnimationCurve m_Value = AnimationCurve.Linear( 0, 0, 1, 1);
		[NonSerialized]
		SkinnedMeshRenderer m_Renderer;
	}
}