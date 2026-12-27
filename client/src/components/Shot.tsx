import type { Picture } from '../api/types'
import { isPhone } from '../lib/pictures'

export function Shot({ picture, eager = false }: { picture: Picture; eager?: boolean }) {
  return (
    <img
      className={isPhone(picture) ? 'shot shot-phone' : 'shot'}
      src={picture.url}
      alt={picture.altText}
      width={picture.width}
      height={picture.height}
      loading={eager ? 'eager' : 'lazy'}
      fetchPriority={eager ? 'high' : 'auto'}
      decoding="async"
    />
  )
}
