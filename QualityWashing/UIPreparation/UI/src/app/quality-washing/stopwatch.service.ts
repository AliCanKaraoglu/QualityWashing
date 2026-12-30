import { Injectable } from '@angular/core';

@Injectable({
    providedIn: 'root'
})
export class StopwatchService {
    elapsedSeconds = 0;
    private timer: any = null;

    start(): void {
        this.reset();
        this.resume();
    }

    resume(): void {
        if (this.timer) return;
        this.timer = setInterval(() => {
            this.elapsedSeconds++;
        }, 1000);
    }

    pause(): void {
        if (this.timer) {
            clearInterval(this.timer);
            this.timer = null;
        }
    }

    reset(): void {
        this.pause();
        this.elapsedSeconds = 0;
    }

    getFormattedTime(): string {
        const mins = Math.floor(this.elapsedSeconds / 60);
        const secs = this.elapsedSeconds % 60;
        const mm = mins < 10 ? '0' + mins : '' + mins;
        const ss = secs < 10 ? '0' + secs : '' + secs;
        return `${mm}:${ss}`;
    }
}