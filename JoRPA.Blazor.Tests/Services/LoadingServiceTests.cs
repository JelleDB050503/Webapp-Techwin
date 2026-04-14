using JoRPA.Blazor.Services;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unittests voor LoadingService
/// Test beheer van laadstatussen en afhandeling van asynchrone operaties
/// </summary>
public class LoadingServiceTests
{
    private readonly LoadingService _service;

    public LoadingServiceTests()
    {
        _service = new LoadingService();
    }

    [Fact]
    public void StartLoading_WithDefaultKey_SetsLoading()
    {
        // Act
        _service.StartLoading();

        // Assert
        Assert.True(_service.IsLoading());
        Assert.True(_service.IsAnyLoading());
    }

    [Fact]
    public void StartLoading_WithCustomKey_SetsLoadingForKey()
    {
        // Act
        _service.StartLoading("operation1");

        // Assert
        Assert.True(_service.IsLoading("operation1"));
        Assert.True(_service.IsAnyLoading());
    }

    [Fact]
    public void StopLoading_WithDefaultKey_ClearsLoading()
    {
        // Arrange
        _service.StartLoading();

        // Act
        _service.StopLoading();

        // Assert
        Assert.False(_service.IsLoading());
        Assert.False(_service.IsAnyLoading());
    }

    [Fact]
    public void StopLoading_WithCustomKey_ClearsLoadingForKey()
    {
        // Arrange
        _service.StartLoading("operation1");

        // Act
        _service.StopLoading("operation1");

        // Assert
        Assert.False(_service.IsLoading("operation1"));
        Assert.False(_service.IsAnyLoading());
    }

    [Fact]
    public void StopLoading_WithUnknownKey_DoesNotThrow()
    {
        // Act & Assert (should not throw)
        _service.StopLoading("unknown-key");
        Assert.False(_service.IsAnyLoading());
    }

    [Fact]
    public void IsLoading_WithUnknownKey_ReturnsFalse()
    {
        // Act
        var result = _service.IsLoading("unknown-key");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void MultipleOperations_CanTrackIndependently()
    {
        // Act
        _service.StartLoading("op1");
        _service.StartLoading("op2");
        _service.StopLoading("op1");

        // Assert
        Assert.False(_service.IsLoading("op1"));
        Assert.True(_service.IsLoading("op2"));
        Assert.True(_service.IsAnyLoading()); // op2 still loading
    }

    [Fact]
    public void IsAnyLoading_WithMultipleOperations_ReturnsTrueIfAnyLoading()
    {
        // Act
        _service.StartLoading("op1");
        _service.StartLoading("op2");
        _service.StartLoading("op3");

        // Assert
        Assert.True(_service.IsAnyLoading());
    }

    [Fact]
    public void IsAnyLoading_WhenAllStopped_ReturnsFalse()
    {
        // Act
        _service.StartLoading("op1");
        _service.StartLoading("op2");
        _service.StopLoading("op1");
        _service.StopLoading("op2");

        // Assert
        Assert.False(_service.IsAnyLoading());
    }

    [Fact]
    public void ResetAll_ClearsAllLoadingStates()
    {
        // Arrange
        _service.StartLoading("op1");
        _service.StartLoading("op2");
        _service.StartLoading("op3");

        // Act
        _service.ResetAll();

        // Assert
        Assert.False(_service.IsLoading("op1"));
        Assert.False(_service.IsLoading("op2"));
        Assert.False(_service.IsLoading("op3"));
        Assert.False(_service.IsAnyLoading());
    }

    [Fact]
    public async Task ExecuteAsync_WithAction_SetAndClearsLoading()
    {
        // Arrange
        var executed = false;
        var wasLoadingDuringExecution = false;

        async Task operation()
        {
            executed = true;
            wasLoadingDuringExecution = _service.IsLoading();
            await Task.Delay(10);
        }

        // Act
        await _service.ExecuteAsync(operation);

        // Assert
        Assert.True(executed);
        Assert.True(wasLoadingDuringExecution);
        Assert.False(_service.IsLoading());
    }

    [Fact]
    public async Task ExecuteAsync_WithFunc_SetAndClearsLoading()
    {
        // Arrange
        var resultValue = "result";
        var wasLoadingDuringExecution = false;

        async Task<string> operation()
        {
            wasLoadingDuringExecution = _service.IsLoading();
            await Task.Delay(10);
            return resultValue;
        }

        // Act
        string? returnedValue = await _service.ExecuteAsync(operation);

        // Assert
        Assert.Equal(resultValue, returnedValue);
        Assert.True(wasLoadingDuringExecution);
        Assert.False(_service.IsLoading());
    }

    [Fact]
    public async Task ExecuteAsync_WithCustomKey_TracksCorrectly()
    {
        // Arrange
        var executed = false;

        async Task operation()
        {
            executed = true;
            Assert.True(_service.IsLoading("custom"));
            await Task.Delay(10);
        }

        // Act
        await _service.ExecuteAsync(operation, "custom");

        // Assert
        Assert.True(executed);
        Assert.False(_service.IsLoading("custom"));
    }

    [Fact]
    public async Task ExecuteAsync_WhenThrows_StillClearsLoading()
    {
        // Arrange
        async Task operation()
        {
            await Task.Delay(10);
            throw new InvalidOperationException("Test error");
        }

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.ExecuteAsync(operation));
        Assert.False(_service.IsLoading());
    }

    [Fact]
    public void OnLoadingStateChanged_EventIsRaised()
    {
        // Arrange
        var eventRaised = false;
        _service.OnLoadingStateChanged += () => eventRaised = true;

        // Act
        _service.StartLoading();

        // Assert
        Assert.True(eventRaised);
    }

    [Fact]
    public void OnLoadingStateChanged_RaisedOnStop()
    {
        // Arrange
        _service.StartLoading();
        var eventRaised = false;
        _service.OnLoadingStateChanged += () => eventRaised = true;

        // Act
        _service.StopLoading();

        // Assert
        Assert.True(eventRaised);
    }

    [Fact]
    public void OnLoadingStateChanged_RaisedOnReset()
    {
        // Arrange
        _service.StartLoading();
        var eventRaised = false;
        _service.OnLoadingStateChanged += () => eventRaised = true;

        // Act
        _service.ResetAll();

        // Assert
        Assert.True(eventRaised);
    }
}



