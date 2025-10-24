
using UnityEngine;
using UnityEditor;
using System.Linq;

namespace Knit.Volume.Editor
{
	[CustomEditor( typeof( VolumeElement), true)]
	internal class VolumeElementEditor : UnityEditor.Editor
	{
		protected virtual void OnEnable()
		{
			if( target is VolumeElement element)
			{
				VolumeController[] volumes = element.GetComponentsInParent<VolumeController>();
				
				for( int i0 = 0; i0 < volumes.Length; ++i0)
				{
					if( volumes[ i0].Contains( element) != false)
					{
						m_Controller = volumes[ i0];
						break;
					}
				}
			}
		}
		protected virtual void OnDisable()
		{
			m_Controller = null;
		}
		public override void OnInspectorGUI()
		{
			if( target is VolumeElement element)
			{
				m_Controller = OnControllerGUI( m_Controller, element);
			}
			OnInspectorGUI( m_Controller, serializedObject);
		}
		public static void OnInspectorGUI( VolumeController controller, SerializedObject serializedObject)
		{
			serializedObject.UpdateIfRequiredOrScript();
			SerializedProperty serializedProperty = serializedObject.GetIterator();
			
			while( serializedProperty.NextVisible( true) != false)
			{
				if( serializedProperty.name != "m_Script")
				{
					EditorGUI.BeginChangeCheck();
					EditorGUILayout.PropertyField( serializedProperty);
					if( EditorGUI.EndChangeCheck() != false)
					{
						controller?.Evaluate();
					}
				}
			}
			serializedObject.ApplyModifiedProperties();
		}
		protected static VolumeController OnControllerGUI( VolumeController controller, VolumeElement element)
		{
			var volumes = element.GetComponentsInParent<VolumeController>().Prepend( null).ToArray();
			var volumeContents = volumes.Select( x => new GUIContent( x?.GetNameLabel() ?? "None")).ToArray();
			int selectedIndex = 0;
			
			for( int i0 = 1; i0 < volumes.Length; ++i0)
			{
				if( volumes[ i0] == controller)
				{
					selectedIndex = i0;
				}
			}
			EditorGUI.BeginChangeCheck();
			var controlRect = EditorGUILayout.GetControlRect();
			var popupRect = controlRect;
			popupRect.xMax -= 15;
			selectedIndex = EditorGUI.Popup( popupRect, new GUIContent( "Controller"), selectedIndex, volumeContents);
			if( EditorGUI.EndChangeCheck() != false)
			{
				controller?.Remove( element);
				controller = volumes[ selectedIndex];
				controller?.Add( element);
			}
			using( new EditorGUI.DisabledScope( controller == null))
			{
				var buttonRect = controlRect;
				buttonRect.xMin += popupRect.width + 1;
				
				if( GUI.Button( buttonRect, EditorGUIUtility.TrIconContent( "d_UnityEditor.FindDependencies"), EditorStyles.iconButton) != false)
				{
					EditorGUIUtility.PingObject( controller);
				}
			}
			if( controller != null)
			{
				EditorGUI.BeginChangeCheck();
				float value = EditorGUILayout.Slider( "Value", controller.Value, 0, 1);
				if( EditorGUI.EndChangeCheck() != false)
				{
					controller.Evaluate( value);
				}
			}
			return controller;
		}
		VolumeController m_Controller;
	}
}
