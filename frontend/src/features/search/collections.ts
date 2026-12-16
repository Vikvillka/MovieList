export interface CollectionDefinition {
  key: string
  title: string
}

// Keys match the backend collection keys; the order is the display order.
export const COLLECTIONS: CollectionDefinition[] = [
  { key: 'top_rated', title: 'Top Rated' },
  { key: 'new_releases', title: 'New Releases' },
  { key: 'thriller', title: 'Thriller' },
  { key: 'horror', title: 'Horror' },
  { key: 'drama', title: 'Drama' },
  { key: 'comedy', title: 'Comedy' },
  { key: 'sci_fi', title: 'Sci-Fi' },
  { key: 'action', title: 'Action' },
  { key: 'animation', title: 'Animation' },
]
