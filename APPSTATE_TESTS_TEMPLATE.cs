// AppState Tests - Create file: JoRPA.Blazor.Tests/Services/AppStateTests.cs
// Copy everything below

using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services;

namespace JoRPA.Blazor.Tests.Services;

public class AppStateTests
{
    private readonly AppState _appState;

    public AppStateTests() => _appState = new AppState();

    [Fact]
    public void SetCurrentUser_SetsUser()
    {
        var user = new User { Id = "1", Name = "John", Initials = "JD", Roles = new() };
        _appState.SetCurrentUser(user);
        Assert.Equal("John", _appState.CurrentUser?.Name);
    }

    [Fact]
    public void Logout_ClearsState()
    {
        _appState.SetCurrentUser(new User { Id = "1", Name = "Test", Initials = "T", Roles = new() });
        _appState.Logout();
        Assert.Null(_appState.CurrentUser);
    }

    [Fact]
    public void UpdateItemStatus_UpdatesItem()
    {
        var ws = _appState.Worksites.First();
        var item = ws.Items.First();
        _appState.UpdateItemStatus(ws.Id, item.Id, ItemStatus.Installed, "Done", null);
        Assert.Equal(ItemStatus.Installed, item.Status);
    }

    [Fact]
    public void AddNote_CreatesNote()
    {
        var ws = _appState.Worksites.First();
        var before = ws.Notes.Count;
        _appState.AddNote(ws.Id, "Test", "John", false, null);
        Assert.Equal(before + 1, ws.Notes.Count);
    }

    [Fact]
    public void AddMaterial_AddsMaterial()
    {
        var ws = _appState.Worksites.First();
        var article = new Article { Code = "W1", Name = "Window", Unit = "pcs", Price = 100m };
        var before = ws.Materials.Count;
        _appState.AddMaterial(ws.Id, article, 5);
        Assert.Equal(before + 1, ws.Materials.Count);
    }

    [Fact]
    public void RemoveMaterial_RemovesMaterial()
    {
        var ws = _appState.Worksites.First();
        var article = new Article { Code = "W1", Name = "Window", Unit = "pcs", Price = 100m };
        _appState.AddMaterial(ws.Id, article, 1);
        var mat = ws.Materials.Last();
        _appState.RemoveMaterial(ws.Id, mat.Id);
        Assert.DoesNotContain(mat, ws.Materials);
    }

    [Fact]
    public void AddWorkedHours_AddsHours()
    {
        var ws = _appState.Worksites.First();
        var before = ws.WorkedHours.Count;
        _appState.AddWorkedHours(ws.Id, "John", 8.5m, "Installer");
        Assert.Equal(before + 1, ws.WorkedHours.Count);
    }

    [Fact]
    public void AddWorkedHours_WithZero_DoesNotAdd()
    {
        var ws = _appState.Worksites.First();
        var before = ws.WorkedHours.Count;
        _appState.AddWorkedHours(ws.Id, "John", 0m, "Installer");
        Assert.Equal(before, ws.WorkedHours.Count);
    }

    [Fact]
    public void RemoveWorkedHours_RemovesHours()
    {
        var ws = _appState.Worksites.First();
        _appState.AddWorkedHours(ws.Id, "John", 8m, "Installer");
        var entry = ws.WorkedHours.Last();
        _appState.RemoveWorkedHours(ws.Id, entry.Id);
        Assert.DoesNotContain(entry, ws.WorkedHours);
    }

    [Fact]
    public void RegisterArrival_SetsArrivalTime()
    {
        var ws = _appState.Worksites.First();
        ws.Attendance = null;
        var time = DateTime.Now;
        _appState.RegisterArrival(ws.Id, time);
        Assert.NotNull(ws.Attendance);
        Assert.Equal(time, ws.Attendance.ArrivalTime);
    }

    [Fact]
    public void RegisterDeparture_SetsDepartureTime()
    {
        var ws = _appState.Worksites.First();
        ws.Attendance = null;
        var time = DateTime.Now;
        _appState.RegisterDeparture(ws.Id, time);
        Assert.NotNull(ws.Attendance);
        Assert.Equal(time, ws.Attendance.DepartureTime);
    }

    [Fact]
    public void ClearAttendance_ClearsRecord()
    {
        var ws = _appState.Worksites.First();
        _appState.RegisterArrival(ws.Id, DateTime.Now);
        _appState.ClearAttendance(ws.Id);
        Assert.Null(ws.Attendance);
    }

    [Fact]
    public void SaveSignature_MarksCompleted()
    {
        var ws = _appState.Worksites.First();
        ws.Status = WorksiteStatus.InProgress;
        _appState.SaveSignature(ws.Id, "Jane", "sig-data");
        Assert.Equal(WorksiteStatus.Completed, ws.Status);
        Assert.Equal("Jane", ws.CustomerName);
    }

    [Fact]
    public void AddPhoto_CreatesPhoto()
    {
        var ws = _appState.Worksites.First();
        var item = ws.Items.First();
        _appState.AddPhoto(ws.Id, item.Id, "photo-data");
        var photos = _appState.GetPhotos(ws.Id, item.Id);
        Assert.Single(photos);
    }

    [Fact]
    public void AddPhoto_Multiple_StoresBoth()
    {
        var ws = _appState.Worksites.First();
        var item = ws.Items.First();
        _appState.AddPhoto(ws.Id, item.Id, "photo1");
        _appState.AddPhoto(ws.Id, item.Id, "photo2");
        var photos = _appState.GetPhotos(ws.Id, item.Id);
        Assert.Equal(2, photos.Count);
    }

    [Fact]
    public void GetPhotos_EmptyWhenNone()
    {
        var ws = _appState.Worksites.First();
        var item = ws.Items.First();
        var photos = _appState.GetPhotos(ws.Id, item.Id);
        Assert.Empty(photos);
    }

    [Fact]
    public void DeletePhoto_RemovesPhoto()
    {
        var ws = _appState.Worksites.First();
        var item = ws.Items.First();
        _appState.AddPhoto(ws.Id, item.Id, "photo");
        var photoId = _appState.GetPhotos(ws.Id, item.Id).First().Id;
        var result = _appState.DeletePhoto(ws.Id, item.Id, photoId);
        Assert.True(result);
        Assert.Empty(_appState.GetPhotos(ws.Id, item.Id));
    }

    [Fact]
    public void DeletePhoto_InvalidId_ReturnsFalse()
    {
        var result = _appState.DeletePhoto("ws", "item", "invalid");
        Assert.False(result);
    }

    [Fact]
    public void UpdateWorksiteStatus_ChangesStatus()
    {
        var ws = _appState.Worksites.First();
        _appState.UpdateWorksiteStatus(ws.Id, WorksiteStatus.Completed);
        Assert.Equal(WorksiteStatus.Completed, ws.Status);
    }

    [Fact]
    public void GetWorksite_ReturnsWorksite()
    {
        var ws = _appState.Worksites.First();
        var result = _appState.GetWorksite(ws.Id);
        Assert.Equal(ws.Id, result?.Id);
    }

    [Fact]
    public void GetWorksite_InvalidId_ReturnsNull()
    {
        var result = _appState.GetWorksite("invalid");
        Assert.Null(result);
    }
}

