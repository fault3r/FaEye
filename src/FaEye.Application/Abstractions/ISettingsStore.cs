
using System;
using System.Threading;
using System.Threading.Tasks;
using FaEye.Core.Eye;

namespace FaEye.Application.Abstractions;

public interface ISettingsStore
{
    Task<EyeSettings> LoadAsync(
        CancellationToken cancellationToken = default);

    Task SaveAsync(
        EyeSettings settings,
        CancellationToken cancellationToken = default);
}