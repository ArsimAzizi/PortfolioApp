import type { Picture } from '../api/types'

export const isPhone = (picture: Picture) => picture.height > picture.width
export const isWide = (picture: Picture) => !isPhone(picture)
