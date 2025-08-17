<%@ Page Title="COMP266_Final_Project" Async="true" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="COMP266FinalProject.aspx.cs" Inherits="LO1EyeMaxCinemas.FinalProject_UI.COMP266FinalProject" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <h2>EyeMax Theaters TMDB Movie Lists</h2>
        <h3>Select a Movie List to View</h3>

        <%--Drop down list for TMDB--%>
        <asp:DropDownList ID="ddlMoviesTMDB" AutoPostBack="true" runat="server" OnSelectedIndexChanged="ddlMoviesTMDB_SelectedIndexChanged">
            <asp:ListItem Selected="True" Text="Now Playing" Value="now_playing" />
            <asp:ListItem Text="Popular" Value="popular" />
            <asp:ListItem Text="Upcoming" Value="upcoming" />
        </asp:DropDownList>

        <br />

        <asp:UpdatePanel runat="server">
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="ddlMoviesTMDB" />
            </Triggers>
            <ContentTemplate>
                <%--GridView for TMDB Movies--%>
                <asp:GridView runat="server" ID="grdMoviesFromTMDB"
                    AutoGenerateColumns="false" CssClass="table table-hover">
                    <Columns>
                        <asp:ImageField DataImageUrlFormatString="https://image.tmdb.org/t/p/w92/{0}" DataImageUrlField="poster_path" />
                        <asp:BoundField DataField="title" HeaderText="Title"></asp:BoundField>
                        <asp:BoundField DataField="overview" HeaderText="Overview"></asp:BoundField>
                        <asp:BoundField DataField="vote_average" HeaderText="Vote Average"></asp:BoundField>
                        <asp:BoundField DataField="vote_count" HeaderText="Vote Count"></asp:BoundField>
                    </Columns>
                </asp:GridView>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>
