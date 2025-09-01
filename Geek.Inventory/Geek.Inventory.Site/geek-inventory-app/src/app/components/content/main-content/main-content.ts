import {Component, OnInit, signal} from '@angular/core';
import {ComicsTableComponent} from '../comics-table/comics-table';
import axios from 'axios';
import {FormsModule, ReactiveFormsModule} from '@angular/forms';
import {ActionsRow} from '../actions-row/actions-row';

interface Language {
  id: number;
  languageName: string;
}

interface Language {
  id: number;
  languageName: string;
}

interface Author {
  id: number;
  firstName: string;
  lastName: string;
}

interface Publisher {
  id: number;
  companyName: string;
}

interface Series {
  id: number;
  seriesName: string;
}

@Component({
  selector: 'app-main-content',
  imports: [ComicsTableComponent, ActionsRow, FormsModule, ReactiveFormsModule],
  templateUrl: './main-content.html',
  styleUrl: './main-content.css'
})
export class MainContent implements OnInit {

  newItem = {
    greekTitle: '',
    originalTitle: '',
    year: '',
    publisher: '',
    author: '',
    seriesNumber: '',
    partNumber: '',
    series: '',
    languageName: '',
    comments: ''
  };
  languages: Language[] = [];
  authors: Author[] = [];
  series: Series[] = [];
  publishers: Publisher[] = [];
  data = signal<any[]>([]);
  newComic = signal<any>(this.newItem);
  loading = signal(true);
  error = signal<string | null>(null);
  selectedItem = signal<any | null>(null);
  editModalOpen = signal(false);
  insertModalOpen = signal(false);
  isActionModalOpen = signal(false);
  currentActionType = '';
  inputActionValue = '';

  openActionModal(type: string) {
    this.currentActionType = type;
    this.isActionModalOpen.set(true);
  }

  closeActionModal() {
    this.isActionModalOpen.set(false);
    this.inputActionValue = '';
  }

  async saveAction() {
    let payload: any = {};
    switch (this.currentActionType) {
      case 'Author':
        let nameParts = this.inputActionValue.split(' ');
        payload.firstName = nameParts[0];
        payload.lastName = nameParts[1];
        break;
      case 'Publisher':
        payload.companyName = this.inputActionValue;
        break;
      case 'Language':
        payload.languageName = this.inputActionValue;
        break;
      case 'Series':
        payload.seriesName = this.inputActionValue;
        break;
    }

    try {
      const token = localStorage.getItem('auth_token');
      const response = await axios.put(
        `http://localhost:5211/api/${this.currentActionType}`,
        payload,
        {
          headers: {
            Authorization: `Bearer ${token}`
          }
        }
      );

      this.closeActionModal();
    } catch (err) {
      console.error(err);
      alert('Failed to save item');
    }
  }

  async submitNewComic() {
    try {
      const token = localStorage.getItem('auth_token');
      const response = await axios.put(
        `http://localhost:5211/api/Comic`,
        this.newComic(),
        {
          headers: {
            Authorization: `Bearer ${token}`
          }
        }
      );
      this.data.update(list => [...list, response.data]);

      this.closeCreateModal();
    } catch (err) {
      console.error(err);
      alert('Failed to save item');
    }
  }

  createComic() {
    this.insertModalOpen.set(true);
  }

  updateEntry(item: any) {
    this.selectedItem.set({...item});
    this.editModalOpen.set(true);
  }

  closeCreateModal() {
    this.insertModalOpen.set(false);

  }

  closeEditModal() {
    this.editModalOpen.set(false);
    this.selectedItem.set(null);
  }

  async saveEdit() {
    if (!this.selectedItem()) return;

    try {
      const token = localStorage.getItem('auth_token');
      const response = await axios.put(
        `http://localhost:5211/api/Comic/${this.selectedItem().id}`,
        this.selectedItem(),
        {
          headers: {
            Authorization: `Bearer ${token}`
          }
        }
      );

      // Update the table locally without refetching
      const updated = this.data().map(item =>
        item.id === this.selectedItem().id ? response.data : item
      );
      this.data.set(updated);

      this.closeEditModal();
    } catch (err) {
      console.error(err);
      alert('Failed to save changes');
    }
  }

  async deleteEntry(item: any) {
    try {
      const token = localStorage.getItem('auth_token');
      const response = await axios.delete(`http://localhost:5211/api/Comic/${item.id}`,
        {
          headers: {
            Authorization: `Bearer ${token}`
          }
        });
      const updated = this.data().filter(t => t.id !== item.id);
      this.data.set(updated);
    } catch (err) {
      console.error(err);
      alert('Failed to delete entry');
    }
  }

  async ngOnInit() {
    try {
      const token = localStorage.getItem('auth_token');
      const response = await axios.get('http://localhost:5211/api/Comic/all', {
        headers: {
          Authorization: `Bearer ${token}`
        }
      });
      console.log(response);
      this.data.set(response.data);

      const langResponse = await axios.get('http://localhost:5211/api/Language/all', {
        headers: {
          Authorization: `Bearer ${token}`
        }
      });
      this.languages = langResponse.data;

      const authorResponse = await axios.get('http://localhost:5211/api/Author/all', {
        headers: {
          Authorization: `Bearer ${token}`
        }
      });
      this.authors = authorResponse.data;

      const publisherResponse = await axios.get('http://localhost:5211/api/Publisher/all', {
        headers: {
          Authorization: `Bearer ${token}`
        }
      });
      this.publishers = publisherResponse.data;

      const seriesResponse = await axios.get('http://localhost:5211/api/Series/all', {
        headers: {
          Authorization: `Bearer ${token}`
        }
      });
      this.series = seriesResponse.data;

    } catch (err) {
      this.error.set('Failed to fetch data');
      console.error(err);
    } finally {
      this.loading.set(false);
    }
  }
}
