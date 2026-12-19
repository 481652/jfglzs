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
Imports WindowsApplication1

Namespace uninstall.Internal

	<GeneratedCode("MyTemplate", "11.0.0.0")>
	<HideModuleName()>
	Friend Module Template
	
		' (get) Token: 0x06000006 RID: 6 RVA: 0x0000223E File Offset: 0x0000043E
		<HelpKeyword("My.Computer")>
		Friend ReadOnly Property CountConsumer As Context
			<DebuggerHidden()>
			Get
				Return Template._Request.QueryConsumer()
			End Get
		End Property

	
		' (get) Token: 0x06000007 RID: 7 RVA: 0x0000224A File Offset: 0x0000044A
		<HelpKeyword("My.Application")>
		Friend ReadOnly Property CollectConsumer As Consumer
			<DebuggerHidden()>
			Get
				Return Template.m_Adapter.QueryConsumer()
			End Get
		End Property

	
		' (get) Token: 0x06000008 RID: 8 RVA: 0x00002256 File Offset: 0x00000456
		<HelpKeyword("My.User")>
		Friend ReadOnly Property VisitConsumer As User
			<DebuggerHidden()>
			Get
				Return Template.m_Watcher.QueryConsumer()
			End Get
		End Property

	
		' (get) Token: 0x06000009 RID: 9 RVA: 0x00002262 File Offset: 0x00000462
		<HelpKeyword("My.Forms")>
		Friend ReadOnly Property ResetConsumer As Template.ItemWrapper
			<DebuggerHidden()>
			Get
				Return Template.broadcaster.QueryConsumer()
			End Get
		End Property

	
		' (get) Token: 0x0600000A RID: 10 RVA: 0x0000226E File Offset: 0x0000046E
		<HelpKeyword("My.WebServices")>
		Friend ReadOnly Property ResolveConsumer As Template.AdapterWrapper
			<DebuggerHidden()>
			Get
				Return Template.m_Factory.QueryConsumer()
			End Get
		End Property

	
		Private _Request As Template.ThreadWrapper(Of Context) = New Template.ThreadWrapper(Of Context)()

	
		Private m_Adapter As Template.ThreadWrapper(Of Consumer) = New Template.ThreadWrapper(Of Consumer)()

	
		Private m_Watcher As Template.ThreadWrapper(Of User) = New Template.ThreadWrapper(Of User)()

	
		Private broadcaster As Template.ThreadWrapper(Of Template.ItemWrapper) = New Template.ThreadWrapper(Of Template.ItemWrapper)()

	
		Private m_Factory As Template.ThreadWrapper(Of Template.AdapterWrapper) = New Template.ThreadWrapper(Of Template.AdapterWrapper)()

	
		<MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "uninstall.Internal.ProxyForms")>
		Friend NotInheritable Class ItemWrapper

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

			<CompilerGenerated()>
			<ThreadStatic()>
			Private Shared m_Form1Ref As Form1

			<CompilerGenerated()>
			<ThreadStatic()>
			Private Shared m_Form2Ref As Form2
		End Class

	
		<MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")>
		<EditorBrowsable(EditorBrowsableState.Never)>
		Friend NotInheritable Class AdapterWrapper
		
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
			Friend Function DisableConsumer() As Type
				Return GetType(Template.AdapterWrapper)
			End Function

		
			<DebuggerHidden()>
			<EditorBrowsable(EditorBrowsableState.Never)>
			Public Overrides Function ToString() As String
				Return MyBase.ToString()
			End Function

		
			<DebuggerHidden()>
			Private Shared Function InitConsumer(Of T As New)(instance As T) As T
				Dim result As T
				If instance Is Nothing Then
					result = Activator.CreateInstance(Of T)()
				Else
					result = instance
				End If
				Return result
			End Function

		
			<DebuggerHidden()>
			Private Sub SetupConsumer(Of T)(ByRef gparam_0 As T)
				gparam_0 = Nothing
			End Sub

		
			<EditorBrowsable(EditorBrowsableState.Never)>
			<DebuggerHidden()>
			Public Sub New()
			End Sub
		End Class

	
		<ComVisible(False)>
		<EditorBrowsable(EditorBrowsableState.Never)>
		Friend NotInheritable Class ThreadWrapper(Of T As New)
		
			<DebuggerHidden()>
			Friend Function QueryConsumer() As T
				If Template.ThreadWrapper(Of T).m_FieldWrapper Is Nothing Then
					Template.ThreadWrapper(Of T).m_FieldWrapper = Activator.CreateInstance(Of T)()
				End If
				Return Template.ThreadWrapper(Of T).m_FieldWrapper
			End Function

		
			<EditorBrowsable(EditorBrowsableState.Never)>
			<DebuggerHidden()>
			Public Sub New()
			End Sub

		
			<CompilerGenerated()>
			<ThreadStatic()>
			Private Shared m_FieldWrapper As T
		End Class
	End Module
End Namespace



