using System;
using System.Threading.Tasks;
using UnityEngine;

namespace Game.Common
{
    // async void는 금지라서, 버튼 콜백처럼 기다릴 수 없는 곳은 Forget으로 시작하고 예외는 여기서 로그로 남긴다.
    public static class TaskForgetExtensions
    {
        public static void Forget(this Task task)
        {
            _ = ObserveAsync(task);
        }

        private static async Task ObserveAsync(Task task)
        {
            try
            {
                await task;
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }
    }
}
