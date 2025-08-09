<template>
  <div class="card">
    <div class="card-header pb-0">
      <div class="col-12 text-end">
        <argon-button @click="openAddModal" class="btn btn-primary">
          <i class="fas fa-plus me-2"></i>
          Add New Question
        </argon-button>
      </div>
      <h6>Questions Table</h6>
    </div>

    <div class="card-body px-0 pt-0 pb-2">
      <div class="table-responsive p-0">
        <table class="table align-items-center mb-0">
          <thead>
            <tr>
              <th>Admin</th>
              <th>Question_Type</th>
              <th>Question_Title</th>
              <th class="text-center">Created_At</th>
              <th class="text-center">Edit</th>
              <th class="text-center">Delete</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="q in questionsPaginated" :key="q.id">
              <td>
                <img src="../../assets/img/team-2.jpg" class="avatar avatar-sm me-3" alt="user" />
              </td>
              <td>{{ q.question_Type }}</td>
              <td>{{ q.question_Title }}</td>
              <td class="text-center">{{ formatDateYMD(q.created_At) }}</td>
              <td class="text-center">
                <b-button variant="warning">Edit</b-button>
              </td>
              <td class="text-center">
                <b-button variant="danger" @click="openConfirmModal(q)">Delete</b-button>
              </td>
            </tr>
          </tbody>
        </table>

        <!-- Pagination -->
        <nav aria-label="Page navigation" class="mt-3">
          <ul class="pagination justify-content-center">
            <li class="page-item" :class="{ disabled: currentPage === 1 }">
              <a class="page-link" href="#" @click.prevent="prevPage">
                <i class="fas fa-chevron-left"></i>
              </a>
            </li>

            <li v-for="page in totalPages" :key="page" class="page-item" :class="{ active: currentPage === page }">
              <a class="page-link" href="#" @click.prevent="goToPage(page)">
                {{ page }}
              </a>
            </li>

            <li class="page-item" :class="{ disabled: currentPage === totalPages }">
              <a class="page-link" href="#" @click.prevent="nextPage">
                <i class="fas fa-angle-right"></i>
              </a>
            </li>
          </ul>
        </nav>
      </div>
    </div>

    <!-- Modals -->
    <FormModal v-if="showModal" :visible="showModal" :editId="selectedId" @done="closeModal" />
    <ConfirmModal
      ref="confirmModal"
      title="ยืนยันการลบ"
      message="คุณแน่ใจหรือไม่ว่าต้องการลบรายการนี้?"
      @confirm="handleConfirm"
      @cancel="handleCancel"
    />
  </div>
</template>

<script>
import axios from 'axios';
import ArgonButton from '@/components/ArgonButton.vue';
import FormModal from '@/views/components/CategoriesKeyModal.vue';
import ConfirmModal from '@/views/components/ConfirmModal.vue';
import { BButton } from 'bootstrap-vue-next';

// ตั้งค่า baseURL ให้เรียก API สั้นลง
axios.defaults.baseURL = 'https://peppy-tiramisu-91f4be.netlify.app/api';

export default {
  name: 'QuestionsTable',
  components: { ArgonButton, BButton, ConfirmModal, FormModal },
  data() {
    return {
      questionsAll: [],
      showModal: false,
      currentPage: 1,
      itemsPerPage: 9,
      selectedItem: null,
      selectedId: null,
      isLoading: false
    };
  },
  computed: {
    totalPages() {
      return Math.ceil(this.questionsAll.length / this.itemsPerPage);
    },
    questionsPaginated() {
      const start = (this.currentPage - 1) * this.itemsPerPage;
      return this.questionsAll.slice(start, start + this.itemsPerPage);
    }
  },
  mounted() {
    this.fetchQuestions();
  },
  methods: {
    async fetchQuestions() {
      this.isLoading = true;
      try {
        const res = await axios.get('/questions');
        this.questionsAll = res.data;
      } catch (error) {
        console.error('Error fetching questions:', error);
      } finally {
        this.isLoading = false;
      }
    },
    openAddModal() {
      this.selectedId = null;
      this.showModal = true;
    },
    closeModal() {
      this.showModal = false;
      this.selectedId = null;
      this.fetchQuestions();
    },
    openConfirmModal(item) {
      this.selectedItem = item;
      this.$refs.confirmModal.open();
    },
    formatDateYMD(dateStr) {
      if (!dateStr) return '';
      const date = new Date(dateStr);
      return date.toISOString().split('T')[0];
    },
    nextPage() {
      if (this.currentPage < this.totalPages) this.currentPage++;
    },
    prevPage() {
      if (this.currentPage > 1) this.currentPage--;
    },
    goToPage(page) {
      if (page >= 1 && page <= this.totalPages) {
        this.currentPage = page;
      }
    },
    handleConfirm() {
      // TODO: เขียนฟังก์ชันลบข้อมูล
      console.log('Deleting item:', this.selectedItem);
    },
    handleCancel() {
      this.selectedItem = null;
    }
  }
};
</script>

<style scoped>
.pagination .page-item.active .page-link {
  background-color: #502d1e;
  border-color: #502d1e;
  color: #fff;
}
.pagination .page-link {
  color: #502d1e;
}
.pagination .page-link:hover {
  background-color: #f6f9fc;
}
</style>
