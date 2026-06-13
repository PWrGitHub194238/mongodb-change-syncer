using MongoDB.Driver;

namespace MongoDbChangeSyncer.Core.Constants;

/// <summary>
/// Constants for MongoDB change stream configuration.
/// </summary>
internal static class ChangeStreamConstants
{
    /// <summary>
    /// Default ChangeStreamOptions for the change syncer.
    /// FullDocument = UpdateLookup ensures the full document is available after update operations.
    /// This is required because DocumentUpdateFunc needs access to the document fields
    /// to build the update pipeline for target collections.
    /// </summary>
    public static readonly ChangeStreamOptions DefaultChangeStreamOptions = new()
    {
        FullDocument = ChangeStreamFullDocumentOption.UpdateLookup
    };
}
