import { API_CONSTANTS } from '../constants/api.constants';

export function getPosterUrl(posterPath: string | null): string {
  if (!posterPath) {
    return '';
  }

  if (posterPath.startsWith('http')) {
    return posterPath;
  }

  return `${API_CONSTANTS.BASE_URL}${posterPath}`;
}