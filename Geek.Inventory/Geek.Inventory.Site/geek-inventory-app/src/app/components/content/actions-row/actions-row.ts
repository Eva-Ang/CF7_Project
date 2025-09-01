import {Component, EventEmitter, Output, signal} from '@angular/core';
import {FormsModule, ReactiveFormsModule} from '@angular/forms';

@Component({
  selector: 'app-actions-row',
  imports: [
    FormsModule,
    ReactiveFormsModule
  ],
  templateUrl: './actions-row.html',
  styleUrl: './actions-row.css'
})
export class ActionsRow {
  @Output() createComicRequested = new EventEmitter<{ }>();
  @Output() openActionModal = new EventEmitter<string>();

  onActionClick(type: string) {
    this.openActionModal.emit(type);
  }

  onClick() {
    this.createComicRequested.emit();
  }
}
