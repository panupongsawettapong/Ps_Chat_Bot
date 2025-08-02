<template>
    <div class="modal-backdrop" v-if="visible">
        <div class="modal d-block" tabindex="-1">
            <div class="modal-dialog" role="document">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title" id="exampleModalLabel">กำหนดคำหลักที่เกี่ยวข้องกับแต่ละหมวดหมู่</h5>
                        <button type="button" class="close" @click="closeModal">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <form @submit.prevent="submitForm">
                        <div class="modal-body">
                            <!-- <input v-model="formData.name" placeholder="ชื่อ" required />
            <input v-model="formData.email" placeholder="อีเมล" required /> -->
                            <div class="mb-3">
                                <label>categories – หมวดหมู่ของปัญหา</label>
                                <select class="form-select" v-model="formData.question_Type" required>
                                    <option disabled value>- กรุณาเลือกประเภทคำถาม -</option>
                                    <option value="สมัครงาน">สมัครงาน</option>
                                    <option value="คุณภาพ/มาตรฐาน">คุณภาพ/มาตรฐาน</option>
                                    <option value="ข้อมูลทั่วไป">ข้อมูลทั่วไป</option>
                                    <option value="อื่นๆ">อื่นๆ</option>
                                </select>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" @click="closeModal">Close</button>
                            <button type="submit" class="btn btn-primary">Save changes</button>
                        </div>
                    </form>
                    <p v-if="status">{{ status }}</p>
                </div>
            </div>
        </div>
    </div>
</template>


<script>
import axios from 'axios'

export default {
    props: ['visible', 'editId'],
    emits: ['done'],
    data() {
        return {
            formData: {
                question_Type: '',
                question_Title: '',
                question_Detail: '',
                user_Name: '',
                user_Contact: '',
                priority: '',
                source_Channel: '',
                status: 'new'
            },
            input: '',
            tags: []
        }
    },
    watch: {
        editId: {
            immediate: true,
            handler(newId) {
                if (newId) {
                    this.loadData(newId)
                } else {
                    this.resetForm()
                }
            }
        }
    },
    methods: {
        async loadData(id) {
            try {
                const res = await axios.get(`https://localhost:5275/api/Questions/${id}`)
                this.formData = res.data
            } catch (err) {
                console.error('โหลดข้อมูลผิดพลาด:', err)
                alert('ไม่สามารถโหลดข้อมูลได้')
            }
        },
        resetForm() {
            this.formData = {
                question_Type: '',
                question_Title: '',
                question_Detail: '',
                user_Name: '',
                user_Contact: '',
                priority: '',
                source_Channel: '',
                status: 'new'
            }
            this.tags = []
            this.input = ''
        },
        async submitForm() {
            try {
                this.formData.question_Detail = this.tags.join(',') // เก็บ tags เข้า field เดิม

                if (this.editId) {
                    await axios.put(`https://localhost:5275/api/Questions/${this.editId}`, this.formData)
                    alert('แก้ไขข้อมูลเรียบร้อย')
                } else {
                    await axios.post('https://localhost:5275/api/Questions', this.formData)
                    alert('บันทึกข้อมูลใหม่เรียบร้อย')
                }

                this.$emit('done')
            } catch (error) {
                console.error('เกิดข้อผิดพลาดในการบันทึก:', error)
                alert('เกิดข้อผิดพลาดในการบันทึกข้อมูล')
            }
        },
        closeModal() {
            this.$emit('done')
        }
    }
}
</script>


<style scoped>
.modal-backdrop {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background-color: rgba(0, 0, 0, 0.5);
    z-index: 1050;
}

label {
    display: block;
    text-align: left;
}
</style>
