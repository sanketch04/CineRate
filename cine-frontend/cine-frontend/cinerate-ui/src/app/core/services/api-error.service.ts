
import { Injectable } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class ApiErrorService {

  getMessage(
    error: unknown,
    fallback = 'Something went wrong. Please try again.'
  ): string {

    if (!(error instanceof HttpErrorResponse)) {
      return fallback;
    }

    switch (error.status) {

      case 0:
        return 'Unable to connect to CineRate. Please check your internet connection and try again.';

      case 400: {
        const validationMessage = this.getValidationMessage(error);

        return validationMessage || fallback;
      }

      case 401:
        return 'Your session has expired or your login details are incorrect. Please sign in again.';

      case 403:
        return 'You do not have permission to perform this action.';

      case 404:
        return 'The requested information could not be found.';

      case 409:
        return 'This operation conflicts with existing information. Please check and try again.';

      case 422:
        return 'We could not process your request. Please check the information and try again.';

      case 429:
        return 'Too many requests. Please wait a moment and try again.';

      default:
        if (error.status >= 500) {
          return fallback;
        }

        return 'Something unexpected happened. Please try again.';
    }
  }

  private getValidationMessage(
    error: HttpErrorResponse
  ): string | null {

    const errors = error.error?.errors;

    if (!errors || typeof errors !== 'object') {
      return null;
    }

    const messages = Object.values(errors)
      .flatMap(value => Array.isArray(value) ? value : [])
      .filter((value): value is string => typeof value === 'string');

    return messages.length > 0
      ? messages[0]
      : null;
  }
}
