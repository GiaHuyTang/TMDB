<%@ Page Title="Show Movie Poster Text" Async="true" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AllMoviesShowPosterText.aspx.cs" Inherits="LO1EyeMaxCinemas.AllMoviesShowPosterText" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div>
        <h2>Show Movie Poster</h2>
        <p>Note: since the button click call an async method, the button click must be async AND
            the Page directive at the top of the aspx page musst have Async="true"
        </p>
        <div class="form-group">
            <asp:Label runat="server" ID="lblCategoryId" Text="Enter your Category ID:"></asp:Label>
            <asp:TextBox runat="server" ID="txtCategoryId"></asp:TextBox>

            <asp:Button runat="server" ID="btnShowPoster" Text="Show Image" CssClass="btn btn-dark" OnClick="btnShowPoster_Click" />
        </div>

        <br />
        <br />

        <h3>Movie Poster Image</h3>
        <asp:Image ID="imgMoviePoster" runat="server" />
    </div>
</asp:Content>
