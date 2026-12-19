Imports System
Imports System.CodeDom.Compiler
Imports System.Collections
Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.Diagnostics
Imports System.Reflection
Imports System.Runtime.CompilerServices
Imports System.Runtime.InteropServices
Imports System.Windows.Forms
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.ApplicationServices
Imports Microsoft.VisualBasic.CompilerServices

Namespace przs.Internal

	<GeneratedCode("MyTemplate", "11.0.0.0")>
	<HideModuleName()>
	Friend Module Value
	
		' (get) Token: 0x06000006 RID: 6 RVA: 0x0000223E File Offset: 0x0000043E
		<HelpKeyword("My.Computer")>
		Friend ReadOnly Property PopAttribute As Definition
			<DebuggerHidden()>
			Get
				Return Value.m_Reg.DefineAttribute()
			End Get
		End Property

	
		' (get) Token: 0x06000007 RID: 7 RVA: 0x0000224A File Offset: 0x0000044A
		<HelpKeyword("My.Application")>
		Friend ReadOnly Property SetAttribute As Attribute
			<DebuggerHidden()>
			Get
				Return Value.attr.DefineAttribute()
			End Get
		End Property

	
		' (get) Token: 0x06000008 RID: 8 RVA: 0x00002256 File Offset: 0x00000456
		<HelpKeyword("My.User")>
		Friend ReadOnly Property RemoveAttribute As User
			<DebuggerHidden()>
			Get
				Return Value.m_Method.DefineAttribute()
			End Get
		End Property

	
		' (get) Token: 0x06000009 RID: 9 RVA: 0x00002262 File Offset: 0x00000462
		<HelpKeyword("My.Forms")>
		Friend ReadOnly Property SetupAttribute As Value.Parser
			<DebuggerHidden()>
			Get
				Return Value._State.DefineAttribute()
			End Get
		End Property

	
		' (get) Token: 0x0600000A RID: 10 RVA: 0x0000226E File Offset: 0x0000046E
		<HelpKeyword("My.WebServices")>
		Friend ReadOnly Property FlushAttribute As Value.Connection
			<DebuggerHidden()>
			Get
				Return Value.code.DefineAttribute()
			End Get
		End Property

	
		Private m_Reg As Value.Mock(Of Definition) = New Value.Mock(Of Definition)()

	
		Private attr As Value.Mock(Of Attribute) = New Value.Mock(Of Attribute)()

	
		Private m_Method As Value.Mock(Of User) = New Value.Mock(Of User)()

	
		Private _State As Value.Mock(Of Value.Parser) = New Value.Mock(Of Value.Parser)()

	
		Private code As Value.Mock(Of Value.Connection) = New Value.Mock(Of Value.Connection)()

	
		<MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "przs.Internal.ProxyForms")>
		Friend NotInheritable Class Parser

			<EditorBrowsable(EditorBrowsableState.Never)>
			Public Shared Function Create__Instance__(Of T As Class)(ByRef instance As T) As T
				If instance Is Nothing Then
					If GetType(T).IsSubclassOf(GetType(Global.System.ComponentModel.Component)) OrElse GetType(T).Equals(GetType(Global.System.ComponentModel.Component)) Then
						instance = CType(Global.System.Activator.CreateInstance(GetType(T)), T)
					End If
				End If
				Return instance
			End Function

			<EditorBrowsable(EditorBrowsableState.Never)>
			Public Shared Sub Dispose__Instance__(Of T As Class)(ByRef instance As T)
				If instance IsNot Nothing Then
					If GetType(T).IsSubclassOf(GetType(Global.System.ComponentModel.Component)) OrElse GetType(T).Equals(GetType(Global.System.ComponentModel.Component)) Then
						CType(instance, Global.System.IDisposable).Dispose()
					End If
				End If
				instance = Nothing
			End Sub

			<EditorBrowsable(EditorBrowsableState.Never)>
			Public Shared Property Form1Ref As Form1
				Get
					Return Create__Instance__(m_Form1Ref)
				End Get
				Set(value As Form1)
					m_Form1Ref = value
				End Set
			End Property

			<EditorBrowsable(EditorBrowsableState.Never)>
			Public Shared Property Form2Ref As Form2
				Get
					Return Create__Instance__(m_Form2Ref)
				End Get
				Set(value As Form2)
					m_Form2Ref = value
				End Set
			End Property

			<EditorBrowsable(EditorBrowsableState.Never)>
			Public Shared Property Form3Ref As Form3
				Get
					Return Create__Instance__(m_Form3Ref)
				End Get
				Set(value As Form3)
					m_Form3Ref = value
				End Set
			End Property

			<CompilerGenerated()>
			<ThreadStatic()>
			Private Shared m_Form1Ref As Form1

			<CompilerGenerated()>
			<ThreadStatic()>
			Private Shared m_Form2Ref As Form2

			<CompilerGenerated()>
			<ThreadStatic()>
			Private Shared m_Form3Ref As Form3
		End Class

	
		<EditorBrowsable(EditorBrowsableState.Never)>
		<MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")>
		Friend NotInheritable Class Connection
		
			<DebuggerHidden()>
			<EditorBrowsable(EditorBrowsableState.Never)>
			Public Overrides Function Equals(obj As Object) As Boolean
				Return MyBase.Equals(RuntimeHelpers.GetObjectValue(obj))
			End Function

		
			<EditorBrowsable(EditorBrowsableState.Never)>
			<DebuggerHidden()>
			Public Overrides Function GetHashCode() As Integer
				Return MyBase.GetHashCode()
			End Function

		
			<EditorBrowsable(EditorBrowsableState.Never)>
			<DebuggerHidden()>
			Friend Function MapAttribute() As Type
				Return GetType(Value.Connection)
			End Function

		
			<DebuggerHidden()>
			<EditorBrowsable(EditorBrowsableState.Never)>
			Public Overrides Function ToString() As String
				Return MyBase.ToString()
			End Function

		
			<DebuggerHidden()>
			Private Shared Function RunAttribute(Of T As New)(instance As T) As T
				Dim result As T
				If instance Is Nothing Then
					result = Activator.CreateInstance(Of T)()
				Else
					result = instance
				End If
				Return result
			End Function

		
			<DebuggerHidden()>
			Private Sub VerifyAttribute(Of T)(ByRef gparam_0 As T)
				gparam_0 = Nothing
			End Sub

		
			<EditorBrowsable(EditorBrowsableState.Never)>
			<DebuggerHidden()>
			Public Sub New()
			End Sub
		End Class

	
		<EditorBrowsable(EditorBrowsableState.Never)>
		<ComVisible(False)>
		Friend NotInheritable Class Mock(Of T As New)
		
			<DebuggerHidden()>
			Friend Function DefineAttribute() As T
				If Value.Mock(Of T).m_Dic Is Nothing Then
					Value.Mock(Of T).m_Dic = Activator.CreateInstance(Of T)()
				End If
				Return Value.Mock(Of T).m_Dic
			End Function

		
			<EditorBrowsable(EditorBrowsableState.Never)>
			<DebuggerHidden()>
			Public Sub New()
			End Sub

		
			<ThreadStatic()>
			<CompilerGenerated()>
			Private Shared m_Dic As T
		End Class
	End Module
End Namespace



