import { intervalToDuration } from 'date-fns';

const formatter = new Intl.DurationFormat('en', { style: 'digital', hoursDisplay: 'auto' });

export function prettyPrintDuration(seconds: number): string {
    if(seconds === 0) {
        return '';
    }
    const duration = intervalToDuration({ start: 0, end: seconds * 1000 });
    return formatter.format(duration);
}
