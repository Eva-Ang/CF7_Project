import {Component, EventEmitter, Input, OnInit, Output, Signal, signal} from '@angular/core';
import {FormsModule} from '@angular/forms';
import axios from 'axios';

@Component({
  selector: 'app-comics-table',
  templateUrl: './comics-table.html',
  styleUrls: ['./comics-table.css'],
  standalone: true,
  imports: [FormsModule]
})
export class ComicsTableComponent {
  @Input() data!: Signal<any[]>;
  @Input() loading!: Signal<boolean>;
  @Input() error = signal<string | null>(null);
  @Output() editRequested = new EventEmitter<{ item: any }>();
  @Output() deleteRequested = new EventEmitter<{ item: any }>();

  openEdit(item: any) {
    this.editRequested.emit({ item });
  }

  deleteItem(item: any) {
    this.deleteRequested.emit({ item });
  }
}

