
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

namespace Knit.Volume.Editor
{
	[CustomEditor( typeof( VolumeController), true)]
	sealed class VolumeControllerEditor : UnityEditor.Editor
	{
		void OnEnable()
		{
			m_Label = serializedObject.FindProperty( "m_Label");
			m_Value = serializedObject.FindProperty( "m_Value");
			m_Elements = serializedObject.FindProperty( "m_Elements");
		}
		public override void OnInspectorGUI()
		{
			serializedObject.UpdateIfRequiredOrScript();
			
			EditorGUILayout.PropertyField( m_Label);
			
			EditorGUI.BeginChangeCheck();
			float value = EditorGUILayout.Slider( m_Value.displayName, m_Value.floatValue, 0, 1);
			if( EditorGUI.EndChangeCheck() != false)
			{
				m_Value.floatValue = value;
				
				if( target is VolumeController controller)
				{
					controller.Evaluate();
				}
			}
			serializedObject.ApplyModifiedProperties();
			
			if( m_Elements.arraySize > 0)
			{
				EditorGUILayout.Space();
				m_Elements.isExpanded = Foldout( m_Elements.isExpanded, "Volume Elements");
				
				if( m_Elements.isExpanded != false)
				{
					var missingIndexes = new List<int>();
					
					for( int i0 = 0; i0 < m_Elements.arraySize; ++i0)
					{
						var serializedProperty = m_Elements.GetArrayElementAtIndex( i0);
						
						if( serializedProperty.objectReferenceValue is VolumeElement element)
						{
							using( new GUILayout.VerticalScope( EditorStyles.helpBox))
							{
								Rect controlRect = EditorGUILayout.GetControlRect( false);
								Rect toggleRect = controlRect;
								toggleRect.width = 17;
								element.enabled = EditorGUI.ToggleLeft( toggleRect, string.Empty, element.enabled);
								
								using( new EditorGUI.DisabledScope( true))
								{
									Rect objectRect = controlRect;
									objectRect.xMin += toggleRect.width;
									EditorGUI.ObjectField( objectRect, string.Empty, element, element.GetType(), true);
								}
								++EditorGUI.indentLevel;
								VolumeElementEditor.OnInspectorGUI( target as VolumeController, new SerializedObject( element));
								--EditorGUI.indentLevel;
							}
						}
						else
						{
							using( new GUILayout.VerticalScope( EditorStyles.helpBox))
							{
								Rect controlRect = EditorGUILayout.GetControlRect( false);
								
								using( new EditorGUI.DisabledScope( true))
								{
									Rect objectRect = controlRect;
									EditorGUI.PropertyField( controlRect, serializedProperty);
								}
								missingIndexes.Insert( 0, i0);
							}
						}
					}
					if( missingIndexes.Count > 0)
					{
						using( new EditorGUILayout.HorizontalScope())
						{
							GUILayout.FlexibleSpace();
							
							if( GUILayout.Button( "Clean Elements") != false)
							{
								foreach( var missingIndex in missingIndexes)
								{
									m_Elements.DeleteArrayElementAtIndex( missingIndex);
								}
								serializedObject.ApplyModifiedProperties();
							}
						}
					}
				}
			}
		}
		static bool Foldout( bool display, string caption)
		{
			var rect = EditorGUILayout.GetControlRect( true, FoldoutStyle.fixedHeight);
			rect.xMin -= 16.0f;
			rect.xMax += 4.0f;
			GUI.Box( rect, caption, FoldoutStyle);
			
			if( Event.current.type == EventType.Repaint)
			{
				var toggleRect = new Rect( rect.x + 4f + 16, rect.y + 5f, 13f, 13f);
				EditorStyles.foldout.Draw( toggleRect, false, false, display, false);
			}
			var buttonRect = rect;
			buttonRect.xMax -= 2;
			buttonRect.xMin = buttonRect.xMax - 64;
			buttonRect.yMax -= 2;
			
			if( Event.current.type == EventType.MouseDown && rect.Contains( Event.current.mousePosition) != false)
			{
				display = !display;
				Event.current.Use();
			}
			
			return display;
		}
		static GUIStyle FoldoutStyle
		{
			get
			{
				s_FoldoutStyle ??= new GUIStyle( "IN Title")
				{
					contentOffset = new Vector2( 16, 4),
				};
				return s_FoldoutStyle;
			}
		}
		static GUIStyle s_FoldoutStyle = null;
		SerializedProperty m_Label;
		SerializedProperty m_Value;
		SerializedProperty m_Elements;
	}
}