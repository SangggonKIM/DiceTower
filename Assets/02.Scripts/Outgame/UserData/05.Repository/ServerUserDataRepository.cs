using System;
using System.Threading;
using System.Threading.Tasks;
using Game.Data;
using Game.Network;
using UnityEngine;

namespace Game.Outgame.UserData
{
    public sealed class ServerUserDataRepository : IUserDataRepository
    {
        private readonly IApiClient _apiClient;
        private readonly SaveMigrator _saveMigrator;

        public ServerUserDataRepository(IApiClient apiClient, SaveMigrator saveMigrator)
        {
            _apiClient = apiClient;
            _saveMigrator = saveMigrator;
        }

        public async Task<ApiResult<SaveData>> LoadSaveDataAsync(CancellationToken cancellationToken)
        {
            ApiResult<string> response = await _apiClient.LoadUserDataAsync(cancellationToken);
            if (!response.IsSuccess)
            {
                return response.ToFailureOf<SaveData>();
            }

            bool isNewPlayer = string.IsNullOrEmpty(response.Value);
            if (isNewPlayer)
            {
                return ApiResult<SaveData>.Ok(null);
            }

            if (!TryParseSaveData(response.Value, out SaveData storedSaveData, out string parseError))
            {
                return ApiResult<SaveData>.Fail(ApiErrorCode.InvalidData, parseError);
            }

            if (!_saveMigrator.TryMigrate(storedSaveData, out SaveData migratedSaveData, out string migrationError))
            {
                return ApiResult<SaveData>.Fail(ApiErrorCode.InvalidData, migrationError);
            }

            return ApiResult<SaveData>.Ok(migratedSaveData);
        }

        public Task<ApiResult> SaveSaveDataAsync(SaveData saveData, CancellationToken cancellationToken)
        {
            return _apiClient.SaveUserDataAsync(JsonUtility.ToJson(saveData), cancellationToken);
        }

        private static bool TryParseSaveData(string saveJson, out SaveData saveData, out string error)
        {
            try
            {
                saveData = JsonUtility.FromJson<SaveData>(saveJson);
            }
            catch (ArgumentException exception)
            {
                saveData = null;
                error = $"SaveData JSON 형식 오류 - {exception.Message}";
                return false;
            }

            error = saveData == null ? "SaveData JSON을 읽지 못했다." : string.Empty;
            return saveData != null;
        }
    }
}
