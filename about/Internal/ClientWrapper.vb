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

Namespace about.Internal

	<GeneratedCode("MyTemplate", "11.0.0.0")>
	<HideModuleName()>
	Friend Module ClientWrapper
	
		' (get) Token: 0x06000006 RID: 6 RVA: 0x0000223E File Offset: 0x0000043E
		<HelpKeyword("My.Computer")>
		Friend ReadOnly Property CalcPolicy As ConfigWrapper
			<DebuggerHidden()>
			Get
				Return ClientWrapper._ExceptionWrapper.PrintPolicy()
			End Get
		End Property

	
		' (get) Token: 0x06000007 RID: 7 RVA: 0x0000224A File Offset: 0x0000044A
		<HelpKeyword("My.Application")>
		Friend ReadOnly Property PostPolicy As PolicyWrapper
			<DebuggerHidden()>
			Get
				Return ClientWrapper.m_IdentifierWrapper.PrintPolicy()
			End Get
		End Property

	
		' (get) Token: 0x06000008 RID: 8 RVA: 0x00002256 File Offset: 0x00000456
		<HelpKeyword("My.User")>
		Friend ReadOnly Property AddPolicy As User
			<DebuggerHidden()>
			Get
				Return ClientWrapper.valueWrapper.PrintPolicy()
			End Get
		End Property

	
		' (get) Token: 0x06000009 RID: 9 RVA: 0x00002262 File Offset: 0x00000462
		<HelpKeyword("My.Forms")>
		Friend ReadOnly Property DestroyPolicy As ClientWrapper.SetterWrapper
			<DebuggerHidden()>
			Get
				Return ClientWrapper.stubWrapper.PrintPolicy()
			End Get
		End Property

	
		' (get) Token: 0x0600000A RID: 10 RVA: 0x0000226E File Offset: 0x0000046E
		<HelpKeyword("My.WebServices")>
		Friend ReadOnly Property UpdatePolicy As ClientWrapper.InterpreterWrapper
			<DebuggerHidden()>
			Get
				Return ClientWrapper.rulesWrapper.PrintPolicy()
			End Get
		End Property

	
		Private _ExceptionWrapper As ClientWrapper.RegWrapper(Of ConfigWrapper) = New ClientWrapper.RegWrapper(Of ConfigWrapper)()

	
		Private m_IdentifierWrapper As ClientWrapper.RegWrapper(Of PolicyWrapper) = New ClientWrapper.RegWrapper(Of PolicyWrapper)()

	
		Private valueWrapper As ClientWrapper.RegWrapper(Of User) = New ClientWrapper.RegWrapper(Of User)()

	
		Private stubWrapper As ClientWrapper.RegWrapper(Of ClientWrapper.SetterWrapper) = New ClientWrapper.RegWrapper(Of ClientWrapper.SetterWrapper)()

	
		Private rulesWrapper As ClientWrapper.RegWrapper(Of ClientWrapper.InterpreterWrapper) = New ClientWrapper.RegWrapper(Of ClientWrapper.InterpreterWrapper)()

	
		<EditorBrowsable(EditorBrowsableState.Never)>
		<MyGroupCollection("System.Windows.Forms.Form", "Create__Instance__", "Dispose__Instance__", "about.Internal.ProxyForms")>
		Friend NotInheritable Class SetterWrapper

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
			Private Shared m_Form3Ref As Form3
		End Class

	
		<EditorBrowsable(EditorBrowsableState.Never)>
		<MyGroupCollection("System.Web.Services.Protocols.SoapHttpClientProtocol", "Create__Instance__", "Dispose__Instance__", "")>
		Friend NotInheritable Class InterpreterWrapper
		
			<DebuggerHidden()>
			<EditorBrowsable(EditorBrowsableState.Never)>
			Public Overrides Function Equals(obj As Object) As Boolean
				Return MyBase.Equals(RuntimeHelpers.GetObjectValue(obj))
			End Function

		
			<DebuggerHidden()>
			<EditorBrowsable(EditorBrowsableState.Never)>
			Public Overrides Function GetHashCode() As Integer
				Return MyBase.GetHashCode()
			End Function

		
			<DebuggerHidden()>
			<EditorBrowsable(EditorBrowsableState.Never)>
			Friend Function GetPolicy() As Type
				Return GetType(ClientWrapper.InterpreterWrapper)
			End Function

		
			<EditorBrowsable(EditorBrowsableState.Never)>
			<DebuggerHidden()>
			Public Overrides Function ToString() As String
				Return MyBase.ToString()
			End Function

		
			<DebuggerHidden()>
			Private Shared Function PopPolicy(Of T As New)(instance As T) As T
				Dim result As T
				If instance Is Nothing Then
					result = Activator.CreateInstance(Of T)()
				Else
					result = instance
				End If
				Return result
			End Function

		
			<DebuggerHidden()>
			Private Sub ReadPolicy(Of T)(ByRef gparam_0 As T)
				gparam_0 = Nothing
			End Sub

		
			<EditorBrowsable(EditorBrowsableState.Never)>
			<DebuggerHidden()>
			Public Sub New()
			End Sub
		End Class

	
		<EditorBrowsable(EditorBrowsableState.Never)>
		<ComVisible(False)>
		Friend NotInheritable Class RegWrapper(Of T As New)
		
			<DebuggerHidden()>
			Friend Function PrintPolicy() As T
				If ClientWrapper.RegWrapper(Of T).issuerWrapper Is Nothing Then
					ClientWrapper.RegWrapper(Of T).issuerWrapper = Activator.CreateInstance(Of T)()
				End If
				Return ClientWrapper.RegWrapper(Of T).issuerWrapper
			End Function

		
			<DebuggerHidden()>
			<EditorBrowsable(EditorBrowsableState.Never)>
			Public Sub New()
			End Sub

		
			<CompilerGenerated()>
			<ThreadStatic()>
			Private Shared issuerWrapper As T
		End Class
	End Module
End Namespace



