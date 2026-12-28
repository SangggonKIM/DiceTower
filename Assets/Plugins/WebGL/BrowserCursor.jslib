var BrowserCursorLibrary = {
	$gameCursors: {
		pictures: {},
		nextId: 1,
		shown: '',
		isSupported: true,
		density: function () {
			var canvas = Module['canvas'];
			return canvas.width / canvas.clientWidth;
		},
	},

	GetGameCursorDensity__deps: ['$gameCursors'],
	GetGameCursorDensity: function () {
		return gameCursors.density();
	},

	ForgetGameCursor__deps: ['$gameCursors'],
	ForgetGameCursor: function (id) {
		delete gameCursors.pictures[id];
	},

	RegisterGameCursor__deps: ['$gameCursors'],
	RegisterGameCursor: function (png, length, tipX, tipY) {
		var binary = '';
		for (var index = 0; index < length; index++) {
			binary += String.fromCharCode(HEAPU8[png + index]);
		}
		var id = gameCursors.nextId++;
		gameCursors.pictures[id] = { url: 'data:image/png;base64,' + btoa(binary), tipX: tipX, tipY: tipY };
		return id;
	},

	// 템플릿의 캔버스 스타일이 --game-cursor를 커서로 쓴다. 그림은 화면 픽셀 크기라서 CSS 픽셀로 줄여 보인다.
	ShowGameCursor__deps: ['$gameCursors'],
	ShowGameCursor: function (id) {
		var canvas = Module['canvas'];
		var density = gameCursors.density();
		var shown = id + '@' + density;
		if (gameCursors.shown === shown) {
			return gameCursors.isSupported ? 1 : 0;
		}

		var picture = gameCursors.pictures[id];
		var tip = Math.round(picture.tipX / density) + ' ' + Math.round(picture.tipY / density);
		var cursor = 'image-set(url("' + picture.url + '") ' + density + 'x) ' + tip + ', none';
		gameCursors.shown = shown;
		gameCursors.isSupported = CSS.supports('cursor', cursor);
		if (gameCursors.isSupported) {
			canvas.style.setProperty('--game-cursor', cursor);
		}
		return gameCursors.isSupported ? 1 : 0;
	},

	HideGameCursor__deps: ['$gameCursors'],
	HideGameCursor: function () {
		if (gameCursors.shown !== '') {
			gameCursors.shown = '';
			Module['canvas'].style.removeProperty('--game-cursor');
		}
	},
};

autoAddDeps(BrowserCursorLibrary, '$gameCursors');
mergeInto(LibraryManager.library, BrowserCursorLibrary);
