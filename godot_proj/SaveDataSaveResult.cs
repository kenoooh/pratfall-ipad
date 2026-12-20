public enum SaveDataSaveResult
{
	Success = 0,
	GenericError = 2,
	SerializationFailed = 3,
	OpenFileFailed = 4,
	WriteFileFailed = 5,
	GDKCreateConnectedStorageFailed = 100,
	GDKWriteToStorageFailed = 101,
	GDKInvalidMetaData = 102,
	Switch2SaveDataNotMounted = 300
}
