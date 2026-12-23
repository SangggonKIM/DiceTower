// Unity WebGL의 채널은 source → gain → destination으로 바로 이어진다(BuildTools/lib/Audio.js).
// 배경음 채널만 gain → lowpass → destination으로 바꿔 물속 효과를 내고, 루프 지점을 바꾼다. 효과음은 그대로 둔다.
var BgmWebAudioLibrary = {
	$BgmWebAudio__deps: ['$WEBAudio', '$jsAudioCreateChannel'],
	$BgmWebAudio: {
		// 채널은 배경음과 효과음이 돌려 쓰므로 재생 중인 소리 길이로 배경음을 구분한다.
		minMusicSeconds: 8,
		loopOverlapSeconds: 0,
		filter: null,

		install: function () {
			if (BgmWebAudio.filter || !WEBAudio.audioContext) {
				return;
			}
			var context = WEBAudio.audioContext;
			BgmWebAudio.filter = context.createBiquadFilter();
			BgmWebAudio.filter.type = 'lowpass';
			BgmWebAudio.filter.frequency.value = context.sampleRate / 2;
			BgmWebAudio.filter.connect(context.destination);

			Object.values(WEBAudio.audioInstances).forEach(function (instance) {
				if (instance.configurePanningNodes) {
					BgmWebAudio.attach(instance);
				}
			});
			var createChannel = jsAudioCreateChannel;
			jsAudioCreateChannel = function (callback, userData) {
				var channel = createChannel(callback, userData);
				BgmWebAudio.attach(channel);
				return channel;
			};
		},

		getMusicSeconds: function (channel) {
			var source = channel.source;
			if (!source || source.isPausedMockNode) {
				return 0;
			}
			var duration = source.mediaElement ? source.mediaElement.duration : (source.buffer ? source.buffer.duration : 0);
			return duration >= BgmWebAudio.minMusicSeconds ? duration : 0;
		},

		// Unity는 재생하거나 탭으로 돌아올 때마다 연결과 루프 지점을 다시 정하므로, 그 함수들 뒤에 이어서 고친다.
		attach: function (channel) {
			var configurePanningNodes = channel.configurePanningNodes;
			channel.configurePanningNodes = function () {
				configurePanningNodes.call(channel);
				if (BgmWebAudio.getMusicSeconds(channel) > 0) {
					channel.gain.disconnect();
					channel.gain.connect(BgmWebAudio.filter);
				}
			};
			['playSoundClip', 'resume', 'setLoop', 'setLoopPoints'].forEach(function (name) {
				var original = channel[name];
				channel[name] = function () {
					original.apply(channel, arguments);
					BgmWebAudio.applyLoopPoint(channel);
				};
			});
		},

		applyLoopPoint: function (channel) {
			var musicSeconds = BgmWebAudio.getMusicSeconds(channel);
			if (musicSeconds > 0 && channel.source.loop && !channel.source.mediaElement) {
				channel.source.loopStart = BgmWebAudio.loopOverlapSeconds;
				channel.source.loopEnd = musicSeconds;
			}
		}
	},

	BgmWebAudioSetLoopOverlap__deps: ['$BgmWebAudio'],
	BgmWebAudioSetLoopOverlap: function (overlapSeconds) {
		BgmWebAudio.install();
		BgmWebAudio.loopOverlapSeconds = overlapSeconds;
	},

	BgmWebAudioSetCutoff__deps: ['$BgmWebAudio'],
	BgmWebAudioSetCutoff: function (cutoffHz) {
		BgmWebAudio.install();
		if (BgmWebAudio.filter) {
			BgmWebAudio.filter.frequency.value = Math.min(cutoffHz, WEBAudio.audioContext.sampleRate / 2);
		}
	},

	BgmWebAudioIsRunning__deps: ['$WEBAudio'],
	BgmWebAudioIsRunning: function () {
		return WEBAudio.contextIsRunning ? 1 : 0;
	}
};

mergeInto(LibraryManager.library, BgmWebAudioLibrary);
