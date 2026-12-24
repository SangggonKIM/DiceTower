mergeInto(LibraryManager.library, {
	IsPointerOverCanvas: function () {
		return Module['canvas'].matches(':hover') ? 1 : 0;
	},
});
