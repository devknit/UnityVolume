
using UnityEngine;
using System.Linq;
using System.Collections.Generic;

namespace Knit.Volume
{
	public sealed class VolumeController : MonoBehaviour
	{
		public void Add( VolumeElement element)
		{
			m_Elements.Add( element);
		#if UNITY_EDITOR
			m_Elements = m_Elements
				.Where( x => x != null)
				.OrderBy( x => x.name)
				.ThenBy( x => x.PropertyOrder)
				.ToList();
		#endif
		}
		public void Remove( VolumeElement element)
		{
			m_Elements.Remove( element);
		#if UNITY_EDITOR
			m_Elements = m_Elements
				.Where( x => x != null)
				.OrderBy( x => x.name)
				.ThenBy( x => x.PropertyOrder)
				.ToList();
		#endif
		}
		public bool Contains( VolumeElement element)
		{
			return m_Elements.Contains( element);
		}
		public void Evaluate( float value)
		{
			m_Value = value;
			Evaluate();
		}
		public void Evaluate()
		{
			for( int i0 = 0; i0 < m_Elements.Count; ++i0)
			{
				VolumeElement element = m_Elements[ i0];
				
				if( element == null)
				{
					m_Elements.RemoveAt( i0--);
				}
				else if( element.enabled != false)
				{
					element.Evaluate( m_Value);
				}
			}
		}
		public string GetNameLabel()
		{
			if( string.IsNullOrWhiteSpace( name) == false)
			{
				if( string.IsNullOrWhiteSpace( m_Label) == false)
				{
					return $"{name}@{m_Label}";
				}
				return name;
			}
			if( string.IsNullOrWhiteSpace( m_Label) == false)
			{
				return m_Label;
			}
			return string.Empty;
		}
		public string Label
		{
			get{ return m_Label; }
		}
		public float Value
		{
			get{ return m_Value; }
		}
		[SerializeField]
		string m_Label;
		[SerializeField]
		float m_Value;
		[SerializeField]
		List<VolumeElement> m_Elements = new();
	}
}