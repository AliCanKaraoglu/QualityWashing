import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { QualityWashingService } from './quality-washing.service';
import { LangService } from './lang.service';
import { StopwatchService } from './stopwatch.service';

@Component({
    selector: 'app-control-start',
    template: `
    <div class="main-content">
      <div class="container-fluid">
        <div class="d-flex justify-content-between align-items-center mb-3">
          <h3>{{ section }} - {{ lang.t('controlStartTitle') }}</h3>
          <div>
            <button class="btn btn-secondary btn-sm mr-2" routerLink="/washing-home">{{ lang.t('washingHome') }}</button>
            <button class="btn btn-dark btn-sm" (click)="lang.toggleLang()">{{ lang.currentLang === 'tr' ? 'EN' : 'TR' }}</button>
          </div>
        </div>

        <div class="card p-4">
          <div class="row">
            <!-- Order Autocomplete -->
            <div class="col-md-4 mb-3">
              <mat-form-field class="w-100">
                <input type="text" matInput [placeholder]="lang.t('selectOrder')"
                       [(ngModel)]="orderSearch" (input)="onOrderInput()" [matAutocomplete]="autoOrder">
                <mat-autocomplete #autoOrder="matAutocomplete" (optionSelected)="onOrderSelected($event.option.value)">
                  <mat-option *ngFor="let o of filteredOrders" [value]="o.orderNumber">
                    {{ o.orderNumber }}
                  </mat-option>
                </mat-autocomplete>
              </mat-form-field>
            </div>

            <!-- Auto-filled Model Name -->
            <div class="col-md-4 mb-3">
              <mat-form-field class="w-100">
                <input type="text" matInput [placeholder]="lang.t('modelName')" [(ngModel)]="modelName" readonly>
              </mat-form-field>
            </div>

            <!-- Auto-filled Fabric Type -->
            <div class="col-md-4 mb-3">
              <mat-form-field class="w-100">
                <input type="text" matInput [placeholder]="lang.t('fabricType')" [(ngModel)]="fabricType" readonly>
              </mat-form-field>
            </div>

            <!-- Washing Machine Autocomplete -->
            <div class="col-md-4 mb-3">
              <mat-form-field class="w-100">
                <input type="text" matInput [placeholder]="lang.t('washingMachine')"
                       [(ngModel)]="washingSearch" (input)="onWashingInput()" [matAutocomplete]="autoWashing">
                <mat-autocomplete #autoWashing="matAutocomplete" (optionSelected)="onWashingSelected($event.option.value)">
                  <mat-option *ngFor="let m of filteredWashing" [value]="m.machineName">
                    {{ m.machineName }}
                  </mat-option>
                </mat-autocomplete>
              </mat-form-field>
            </div>

            <!-- Drying Machine Autocomplete -->
            <div class="col-md-4 mb-3">
              <mat-form-field class="w-100">
                <input type="text" matInput [placeholder]="lang.t('dryingMachine')"
                       [(ngModel)]="dryingSearch" (input)="onDryingInput()" [matAutocomplete]="autoDrying">
                <mat-autocomplete #autoDrying="matAutocomplete" (optionSelected)="onDryingSelected($event.option.value)">
                  <mat-option *ngFor="let m of filteredDrying" [value]="m.machineName">
                    {{ m.machineName }}
                  </mat-option>
                </mat-autocomplete>
              </mat-form-field>
            </div>

            <!-- Squeezing Machine Autocomplete -->
            <div class="col-md-4 mb-3">
              <mat-form-field class="w-100">
                <input type="text" matInput [placeholder]="lang.t('squeezingMachine')"
                       [(ngModel)]="squeezingSearch" (input)="onSqueezingInput()" [matAutocomplete]="autoSqueezing">
                <mat-autocomplete #autoSqueezing="matAutocomplete" (optionSelected)="onSqueezingSelected($event.option.value)">
                  <mat-option *ngFor="let m of filteredSqueezing" [value]="m.machineName">
                    {{ m.machineName }}
                  </mat-option>
                </mat-autocomplete>
              </mat-form-field>
            </div>

            <!-- Machine Operator Autocomplete -->
            <div class="col-md-4 mb-3">
              <mat-form-field class="w-100">
                <input type="text" matInput [placeholder]="lang.t('machineOperator')"
                       [(ngModel)]="operatorSearch" (input)="onOperatorInput()" [matAutocomplete]="autoOperator">
                <mat-autocomplete #autoOperator="matAutocomplete" (optionSelected)="onOperatorSelected($event.option.value)">
                  <mat-option *ngFor="let u of filteredOperators" [value]="u.fullName">
                    {{ u.fullName }}
                  </mat-option>
                </mat-autocomplete>
              </mat-form-field>
            </div>

            <!-- Section Manager Autocomplete -->
            <div class="col-md-4 mb-3">
              <mat-form-field class="w-100">
                <input type="text" matInput [placeholder]="lang.t('sectionManager')"
                       [(ngModel)]="managerSearch" (input)="onManagerInput()" [matAutocomplete]="autoManager">
                <mat-autocomplete #autoManager="matAutocomplete" (optionSelected)="onManagerSelected($event.option.value)">
                  <mat-option *ngFor="let u of filteredManagers" [value]="u.fullName">
                    {{ u.fullName }}
                  </mat-option>
                </mat-autocomplete>
              </mat-form-field>
            </div>

            <!-- Total Product Count -->
            <div class="col-md-4 mb-3">
              <mat-form-field class="w-100">
                <input type="number" matInput min="1" [placeholder]="lang.t('totalProductCount')" [(ngModel)]="totalProductCount">
              </mat-form-field>
            </div>

            <!-- Tarpaulin Number -->
            <div class="col-md-4 mb-3">
              <mat-form-field class="w-100">
                <input type="text" matInput [placeholder]="lang.t('tarpaulinNumber')" [(ngModel)]="tarpaulinNumber">
              </mat-form-field>
            </div>

            <!-- Shift Slide Toggle -->
            <div class="col-md-4 mb-3 d-flex align-items-center">
              <span class="mr-3 font-weight-bold">{{ lang.t('shift') }}:</span>
              <mat-slide-toggle [(ngModel)]="isNightShift">
                {{ isNightShift ? lang.t('nightShift') : lang.t('dayShift') }}
              </mat-slide-toggle>
            </div>
          </div>

          <div class="mt-4 text-right">
            <button class="btn btn-success btn-lg" (click)="startControl()">
              {{ lang.t('startControlBtn') }}
            </button>
          </div>
        </div>
      </div>
    </div>
  `
})
export class ControlStartComponent implements OnInit {
    section = 'Zemin';

    orders: any[] = [];
    filteredOrders: any[] = [];
    orderSearch = '';
    selectedOrderId: number | null = null;
    modelName = '';
    fabricType = '';

    washingMachines: any[] = [];
    filteredWashing: any[] = [];
    washingSearch = '';
    selectedWashingId: number | null = null;

    dryingMachines: any[] = [];
    filteredDrying: any[] = [];
    dryingSearch = '';
    selectedDryingId: number | null = null;

    squeezingMachines: any[] = [];
    filteredSqueezing: any[] = [];
    squeezingSearch = '';
    selectedSqueezingId: number | null = null;

    operators: any[] = [];
    filteredOperators: any[] = [];
    operatorSearch = '';
    selectedOperatorId: number | null = null;

    managers: any[] = [];
    filteredManagers: any[] = [];
    managerSearch = '';
    selectedManagerId: number | null = null;

    totalProductCount: number | null = null;
    tarpaulinNumber = '';
    isNightShift = false;

    constructor(
        private route: ActivatedRoute,
        private router: Router,
        private service: QualityWashingService,
        private stopwatch: StopwatchService,
        public lang: LangService
    ) { }

    ngOnInit(): void {
        this.section = this.route.snapshot.paramMap.get('section') || 'Zemin';

        this.service.getOrders().subscribe(res => {
            this.orders = res;
            this.filteredOrders = res;
        });
        this.service.getMachines('Washing').subscribe(res => {
            this.washingMachines = res;
            this.filteredWashing = res;
        });
        this.service.getMachines('Drying').subscribe(res => {
            this.dryingMachines = res;
            this.filteredDrying = res;
        });
        this.service.getMachines('Squeezing').subscribe(res => {
            this.squeezingMachines = res;
            this.filteredSqueezing = res;
        });
        this.service.getUsersByGroup('MachineOperator').subscribe(res => {
            this.operators = res;
            this.filteredOperators = res;
        });
        this.service.getUsersByGroup('SectionManager').subscribe(res => {
            this.managers = res;
            this.filteredManagers = res;
        });
    }

    onOrderInput(): void {
        this.selectedOrderId = null;
        this.modelName = '';
        this.fabricType = '';
        const q = this.orderSearch.toLowerCase();
        this.filteredOrders = this.orders.filter(o => o.orderNumber.toLowerCase().includes(q));
    }
    onOrderSelected(val: string): void {
        const found = this.orders.find(o => o.orderNumber === val);
        if (found) {
            this.selectedOrderId = found.id;
            this.modelName = found.modelName;
            this.fabricType = found.fabricType;
        }
    }

    onWashingInput(): void {
        this.selectedWashingId = null;
        const q = this.washingSearch.toLowerCase();
        this.filteredWashing = this.washingMachines.filter(m => m.machineName.toLowerCase().includes(q));
    }
    onWashingSelected(val: string): void {
        const found = this.washingMachines.find(m => m.machineName === val);
        if (found) this.selectedWashingId = found.id;
    }

    onDryingInput(): void {
        this.selectedDryingId = null;
        const q = this.dryingSearch.toLowerCase();
        this.filteredDrying = this.dryingMachines.filter(m => m.machineName.toLowerCase().includes(q));
    }
    onDryingSelected(val: string): void {
        const found = this.dryingMachines.find(m => m.machineName === val);
        if (found) this.selectedDryingId = found.id;
    }

    onSqueezingInput(): void {
        this.selectedSqueezingId = null;
        const q = this.squeezingSearch.toLowerCase();
        this.filteredSqueezing = this.squeezingMachines.filter(m => m.machineName.toLowerCase().includes(q));
    }
    onSqueezingSelected(val: string): void {
        const found = this.squeezingMachines.find(m => m.machineName === val);
        if (found) this.selectedSqueezingId = found.id;
    }

    onOperatorInput(): void {
        this.selectedOperatorId = null;
        const q = this.operatorSearch.toLowerCase();
        this.filteredOperators = this.operators.filter(u => u.fullName.toLowerCase().includes(q));
    }
    onOperatorSelected(val: string): void {
        const found = this.operators.find(u => u.fullName === val);
        if (found) this.selectedOperatorId = found.id;
    }

    onManagerInput(): void {
        this.selectedManagerId = null;
        const q = this.managerSearch.toLowerCase();
        this.filteredManagers = this.managers.filter(u => u.fullName.toLowerCase().includes(q));
    }
    onManagerSelected(val: string): void {
        const found = this.managers.find(u => u.fullName === val);
        if (found) this.selectedManagerId = found.id;
    }

    startControl(): void {
        if (
            !this.selectedOrderId ||
            !this.selectedWashingId ||
            !this.selectedDryingId ||
            !this.selectedSqueezingId ||
            !this.selectedOperatorId ||
            !this.selectedManagerId ||
            !this.totalProductCount ||
            this.totalProductCount <= 0 ||
            !this.tarpaulinNumber.trim()
        ) {
            alert(this.lang.t('allFieldsRequired'));
            return;
        }

        const payload = {
            section: this.section,
            orderId: this.selectedOrderId,
            washingMachineId: this.selectedWashingId,
            dryingMachineId: this.selectedDryingId,
            squeezingMachineId: this.selectedSqueezingId,
            machineOperatorId: this.selectedOperatorId,
            sectionManagerId: this.selectedManagerId,
            totalProductCount: this.totalProductCount,
            tarpaulinNumber: this.tarpaulinNumber.trim(),
            isNightShift: this.isNightShift
        };

        this.service.startControl(payload).subscribe(res => {
            
            this.stopwatch.start();
            
            this.router.navigate(['/control-active', res.id]);
        }, err => {
            alert(err.error || 'Error');
        });
    }
}