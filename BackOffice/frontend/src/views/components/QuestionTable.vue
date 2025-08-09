<template>
  <div class="card">
    <div class="card-header pb-0">
      <div class="col-12 text-end">
        <argon-button @click="showModal = true" class="btn btn-primary">
          <i class="fas fa-plus me-2"></i>
          Add New question
        </argon-button>
        <FormModal v-if="showModal" :visible="showModal" @done="handleModalDone" />

        <!--         <button type="button" class="btn btn-primary" data-toggle="modal" data-target="#exampleModal">
          Launch demo modal
        </button> -->
      </div>
      <h6>Authors table</h6>
    </div>
    <div class="card-body px-0 pt-0 pb-2">
      <div class="table-responsive p-0">
        <table class="table align-items-center mb-0">
          <thead>
            <tr>
              <th class="text-uppercase text-secondary text-xxs font-weight-bolder opacity-7">
                Admin
              </th>
              <th class="text-uppercase text-secondary text-xxs font-weight-bolder opacity-7">
                Question_Type
              </th>
              <th class="text-uppercase text-secondary text-xxs font-weight-bolder opacity-7 ps-2">
                Question_Title
              </th>
              <th class="text-center text-uppercase text-secondary text-xxs font-weight-bolder opacity-7">
                Email
              </th>
              <th class="text-center text-uppercase text-secondary text-xxs font-weight-bolder opacity-7">
                Source_Channel
              </th>
              <th class="text-center text-uppercase text-secondary text-xxs font-weight-bolder opacity-7">
                Created_At
              </th>
              <th class="text-center text-uppercase text-secondary text-xxs font-weight-bolder opacity-7">
                Partial
              </th>
              <th class="text-center text-uppercase text-secondary text-xxs font-weight-bolder opacity-7">
                Status
              </th>
              <th class="text-center text-uppercase text-secondary text-xxs font-weight-bolder opacity-7">
                Send_Ai
              </th>
              <th class="text-center text-uppercase text-secondary text-xxs font-weight-bolder opacity-7">
                Edit
              </th>
              <th class="text-center text-uppercase text-secondary text-xxs font-weight-bolder opacity-7">
                Delete
              </th>
              <th class="text-secondary opacity-7"></th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="q in questionsPaginated" :key="q.id">
              <td>
                <div class="d-flex px-2 py-1">
                  <div>
                    <img src="../../assets/img/team-2.jpg" class="avatar avatar-sm me-3" alt="user1" />
                  </div>

                </div>
              </td>
              <td>
                <div class="d-flex flex-column justify-content-center">
                  <h6 class="mb-0 text-sm"> {{ q.question_Type }}</h6>
                  <p class="text-xs text-secondary mb-0">

                  </p>
                </div>
              </td>
              <td>
                <!-- <p class="text-xs font-weight-bold mb-0">Manager</p> -->
                <p class="text-xs text-secondary mb-0">{{ q.question_Title }}</p>
              </td>
              <td class="align-middle text-center">
                <a href="javascript:;" class="text-secondary font-weight-bold text-xs" data-toggle="tooltip"
                  data-original-title="Edit user">{{ q.user_Contact }}</a>
              </td>
              <td class="align-middle text-center">
                <a href="javascript:;" class="text-secondary font-weight-bold text-xs" data-toggle="tooltip"
                  data-original-title="Edit user">{{ q.source_Channel }}</a>
              </td>
              <td class="align-middle text-center">
                <span class="text-secondary text-xs font-weight-bold">{{ formatDateYMD(q.created_At) }}</span>
              </td>
              <td class="align-middle text-center">
                <a href="javascript:;" class="text-secondary font-weight-bold text-xs" data-toggle="tooltip"
                  data-original-title="Edit user">{{ q.priority }}</a>
              </td>
              <td class="align-middle text-center text-sm">
                <span class="badge badge-sm bg-gradient-success">Online</span>
              </td>
              <td class="align-middle text-center">
                <b-button variant="info">Send_Question</b-button>
              </td>
              <td class="align-middle text-center">
                <b-button variant="warning" @click="openEdit(q.id)">Edit</b-button>
              </td>
              <td class="align-middle text-center">
                <b-button variant="danger" @click="openConfirmModal(q)">Delete</b-button>
              </td>
            </tr>
          </tbody>
        </table>

        <!-- Modal -->
        <Modal @saved="fetchQuestions" />

        <!-- Pagination แบบ Bootstrap -->
        <nav aria-label="Page navigation" class="mt-3">
          <ul class="pagination justify-content-center">
            <li class="page-item" :class="{ disabled: currentPage === 1 }">
              <a class="page-link" href="#" @click.prevent="prevPage"><i class="fas fa-chevron-left"></i></a>
            </li>

            <li v-for="page in totalPages" :key="page" class="page-item" :class="{ active: currentPage === page }">
              <a class="page-link" href="#" @click.prevent="goToPage(page)">
                {{ page }}
              </a>
            </li>

            <li class="page-item" :class="{ disabled: currentPage === totalPages }">
              <a class="page-link" href="#" @click.prevent="nextPage"><i class="fas fa-angle-right"></i></a>
            </li>
          </ul>
        </nav>

        <FormModal :visible="showModal" :editId="selectedId" @done="handleDone" />


        <!-- ✅ ใช้งานจริง ConfirmModal -->
        <ConfirmModal ref="confirmModal" :title="'ยืนยันการลบ'" :message="'คุณแน่ใจหรือไม่ว่าต้องการลบรายการนี้?'"
          @confirm="handleConfirm" @cancel="handleCancel" />


      </div>
    </div>
  </div>
</template>

<script>
import axios from 'axios';
import ArgonButton from '@/components/ArgonButton.vue';
import FormModal from '@/views/components/QuestionModal.vue';
import ConfirmModal from '@/views/components/ConfirmModal.vue';
import { BButton } from 'bootstrap-vue-next';

export default {
  name: 'QuestionsTable',
  components: {
    ArgonButton,
    BButton,
    ConfirmModal,
    FormModal
  },
  data() {
    return {
      questionsAll: [],       // ← เก็บทั้งหมด
      showModal: false,
      //isLoading: false,
      currentPage: 1,
      itemsPerPage: 9,
      selectedItem: null,
      selectedId: null
    };
  },
  computed: {
    totalPages() {
      return Math.ceil(this.questionsAll.length / this.itemsPerPage);
    },
    questionsPaginated() {
      const start = (this.currentPage - 1) * this.itemsPerPage;
      const end = start + this.itemsPerPage;
      return this.questionsAll.slice(start, end);
    }
  },
  mounted() {
    this.fetchQuestions();
  },
  methods: {
    async fetchQuestions() {
      this.isLoading = true;
      try {
        const res = await axios.get('https://peppy-tiramisu-91f4be.netlify.app/api/questions', {
          headers: {
            'Content-Type': 'application/json'
          }
        });
        this.questionsAll = res.data;
        console.log('API result:', res.data);
      } catch (error) {
        console.error('Error fetching questions:', error);
      } finally {
        this.isLoading = false;
      }
    },
    openEdit(id) {
      this.selectedId = id
      this.showModal = true
    },
    handleDone() {
      this.showModal = false
      this.selectedId = null
      this.fetchQuestions() // โหลดข้อมูลใหม่ถ้าต้องการ
    },
    openConfirmModal(item) {
      this.selectedItem = item;
      this.$refs.confirmModal.open();  // ← เรียกฟังก์ชัน open จาก ConfirmModal.vue
    },
    formatDateYMD(dateStr) {
      if (!dateStr) return '';
      const date = new Date(dateStr);
      const yyyy = date.getFullYear();
      const mm = String(date.getMonth() + 1).padStart(2, '0'); // เดือนต้อง +1
      const dd = String(date.getDate()).padStart(2, '0');
      return `${yyyy}-${mm}-${dd}`;
    },
    nextPage() {
      if (this.currentPage < this.totalPages) this.currentPage++;
    },
    prevPage() {
      if (this.currentPage > 1) this.currentPage--;
    },
    handleModalDone() {
      this.showModal = false;
      this.fetchQuestions();
    },
    goToPage(page) {
      if (page >= 1 && page <= this.totalPages) {
        this.currentPage = page;
      }
    }
  }
};
</script>


<style scoped>
.pagination .page-item.active .page-link {
  background-color: #5e72e4;
  /* สีธีม argon */
  border-color: #5e72e4;
  color: #fff;
}

.pagination .page-link {
  color: #5e72e4;
}

.pagination .page-link:hover {
  background-color: #f6f9fc;
}
</style>