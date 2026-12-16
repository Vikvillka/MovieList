import { COLLECTIONS } from './collections'
import { CollectionRow } from './CollectionRow'

export function CollectionRows() {
  return (
    <div className="collection-rows">
      {COLLECTIONS.map((collection) => (
        <CollectionRow key={collection.key} collectionKey={collection.key} title={collection.title} />
      ))}
    </div>
  )
}
