<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Reporte.aspx.cs" Inherits="ReportViewerTarea.Vista.Reporte" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div class="filtro">

            <asp:Label
                ID="lblJornada"
                runat="server"
                Text="Filtrar Por Jornada">
            </asp:Label>

            <asp:DropDownList
                ID="ddlJornada"
                runat="server"
                AutoPostBack="true"
                OnSelectedIndexChanged="ddlJornada_SelectedIndexChanged">

                <asp:ListItem Text="---Todos---" Value="0"></asp:ListItem>

                <asp:ListItem Text="Mañana" Value="Mañana"></asp:ListItem>

                <asp:ListItem Text="Tarde" Value="Tarde"></asp:ListItem>

                <asp:ListItem Text="Noche" Value="Noche"></asp:ListItem>

            </asp:DropDownList>

        </div>

        <asp:Button ID="btnFiltrar" runat="server" Text=" GenerarReporte" OnClick="btnFiltrar_Click" />



        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    
        <rsweb:reportviewer id="ReportViewer1" runat="server" width="100%" height="600px"></rsweb:reportviewer>
     
    </form>
</body>
</html>

              