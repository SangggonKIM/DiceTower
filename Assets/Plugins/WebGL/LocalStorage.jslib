// 사생활 보호 모드나 저장 차단 설정에서는 localStorage 접근 자체가 예외를 던진다. 그때는 저장된 값이 없는 것으로 본다.
mergeInto(LibraryManager.library, {
	ReadLocalStorage: function (key) {
		var value = '';
		try {
			value = window.localStorage.getItem(UTF8ToString(key)) || '';
		} catch (error) {
			console.warn('localStorage를 읽을 수 없습니다.', error);
		}
		var size = lengthBytesUTF8(value) + 1;
		var buffer = _malloc(size);
		stringToUTF8(value, buffer, size);
		return buffer;
	},

	WriteLocalStorage: function (key, value) {
		try {
			window.localStorage.setItem(UTF8ToString(key), UTF8ToString(value));
		} catch (error) {
			console.warn('localStorage에 저장할 수 없습니다.', error);
		}
	},
});
